package com.example.mdm_mobile.viewmodel;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.example.mdm_mobile.R;

import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.Locale;

public class MainViewModel extends AndroidViewModel {
    private final MutableLiveData<List<String>> _logs = new MutableLiveData<>(new ArrayList<>());
    public final LiveData<List<String>> logs = _logs;

    private final MutableLiveData<String> _cameraStatus = new MutableLiveData<>();
    public final LiveData<String> cameraStatus = _cameraStatus;

    public MainViewModel(@NonNull Application application) {
        super(application);
        _cameraStatus.setValue(getApplication().getString(R.string.camera_status_unknown));
    }

    public void processStatusUpdate(String msg) {
        String time = new SimpleDateFormat("HH:mm:ss", Locale.getDefault()).format(new Date());
        List<String> currentLogs = _logs.getValue();
        if (currentLogs == null) currentLogs = new ArrayList<>();
        
        // Tạo list mới để LiveData nhận diện sự thay đổi
        List<String> updatedLogs = new ArrayList<>(currentLogs);
        
        if ("IN".equalsIgnoreCase(msg)) {
            _cameraStatus.setValue(getApplication().getString(R.string.camera_status_locked));
            updatedLogs.add(String.format(getApplication().getString(R.string.log_camera_locked), time));
        } else if ("OUT".equalsIgnoreCase(msg)) {
            _cameraStatus.setValue(getApplication().getString(R.string.camera_status_open));
            updatedLogs.add(String.format(getApplication().getString(R.string.log_camera_open), time));
        }
        
        _logs.setValue(updatedLogs);
    }
}
