package com.example.mdm_mobile.activity;

import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.SharedPreferences;
import android.os.Build;
import android.os.Bundle;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.content.ContextCompat;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.example.mdm_mobile.R;
import com.example.mdm_mobile.common.LogAdapter;
import com.example.mdm_mobile.common.MDMService;
import com.example.mdm_mobile.databinding.ActivityMainBinding;
import com.example.mdm_mobile.viewmodel.MainViewModel;

public class MainActivity extends AppCompatActivity {
    private ActivityMainBinding binding;
    private MainViewModel viewModel;
    private LogAdapter logAdapter;

    private final BroadcastReceiver statusReceiver = new BroadcastReceiver() {
        @Override
        public void onReceive(Context context, Intent intent) {
            if (MDMService.ACTION_STATUS_CHANGED.equals(intent.getAction())) {
                String status = intent.getStringExtra(MDMService.EXTRA_STATUS);
                if (viewModel != null) {
                    viewModel.processStatusUpdate(status);
                }
            }
        }
    };

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        // Kiểm tra xem đã đăng ký chưa
        SharedPreferences prefs = getSharedPreferences("MDM_PREFS", MODE_PRIVATE);
        String token = prefs.getString("FCM_TOKEN", "");
        String employeeCode = prefs.getString("EMPLOYEE_CODE", "");
        if (token.isEmpty() || employeeCode.isEmpty() || employeeCode.equals("Unknown")) {
            Intent intent = new Intent(this, RegisterActivity.class);
            startActivity(intent);
            finish();
            return;
        }

        binding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());

        viewModel = new ViewModelProvider(this).get(MainViewModel.class);

        setupRecyclerView();
        loadEmployeeInfo();
        startMDMService();
        observeViewModel();
    }

    private void setupRecyclerView() {
        logAdapter = new LogAdapter();
        binding.rvLogs.setLayoutManager(new LinearLayoutManager(this));
        binding.rvLogs.setAdapter(logAdapter);
    }

    private void loadEmployeeInfo() {
        SharedPreferences prefs = getSharedPreferences("MDM_PREFS", MODE_PRIVATE);
        String name = prefs.getString("EMPLOYEE_NAME", "Unknown");
        String code = prefs.getString("EMPLOYEE_CODE", "Unknown");
        String token = prefs.getString("FCM_TOKEN", "Unknown");

        binding.tvDeviceId.setText(getString(R.string.text_device_id, token));
        binding.tvEmployeeInfo.setText(getString(R.string.text_employee_info, name, code));
    }

    private void startMDMService() {
        Intent serviceIntent = new Intent(this, MDMService.class);
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            startForegroundService(serviceIntent);
        } else {
            startService(serviceIntent);
        }
        binding.tvConnectionStatus.setText(R.string.text_mdm_service_active);
    }

    private void observeViewModel() {
        viewModel.logs.observe(this, logs -> {
            logAdapter.submitList(logs);
            if (!logs.isEmpty()) {
                binding.rvLogs.smoothScrollToPosition(logs.size() - 1);
            }
        });

        viewModel.cameraStatus.observe(this, status -> {
            binding.tvCameraStatus.setText(status);
        });
    }

    @Override
    protected void onResume() {
        super.onResume();
        IntentFilter filter = new IntentFilter(MDMService.ACTION_STATUS_CHANGED);
        ContextCompat.registerReceiver(this, statusReceiver, filter, ContextCompat.RECEIVER_EXPORTED);
    }

    @Override
    protected void onPause() {
        super.onPause();
        unregisterReceiver(statusReceiver);
    }

    @Override
    protected void onDestroy() {
        super.onDestroy();
        binding = null;
    }
}
