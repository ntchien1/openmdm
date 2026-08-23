package com.example.mdm_mobile.common;

import android.content.Context;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.Build;
import android.util.Log;
import com.google.firebase.messaging.FirebaseMessagingService;
import com.google.firebase.messaging.RemoteMessage;

public class MyFirebaseMessagingService extends FirebaseMessagingService {
    private static final String TAG = "MyFirebaseService";

    @Override
    public void onNewToken(String token) {
        super.onNewToken(token);
        Log.d(TAG, "FCM Token: " + token);

        SharedPreferences prefs = getSharedPreferences("MDM_PREFS", Context.MODE_PRIVATE);
        String name = prefs.getString("EMPLOYEE_NAME", "Unknown");
        String code = prefs.getString("EMPLOYEE_CODE", "Unknown");

        // Lưu token mới
        prefs.edit().putString("FCM_TOKEN", token).apply();

        // Đăng ký với server
        ApiClient.registerDevice(name, code, token, null);

        // Khởi động lại MDMService để nhận token mới
        Intent intent = new Intent(this, MDMService.class);
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            startForegroundService(intent);
        } else {
            startService(intent);
        }
    }

    @Override
    public void onMessageReceived(RemoteMessage remoteMessage) {
        super.onMessageReceived(remoteMessage);

        if (remoteMessage.getData().size() > 0) {
            String status = remoteMessage.getData().get("status");
            Log.d(TAG, "Received FCM message: " + status);

            // Gửi broadcast để MDMService và UI cùng biết
            Intent intent = new Intent(MDMService.ACTION_STATUS_CHANGED);
            intent.putExtra(MDMService.EXTRA_STATUS, status);
            sendBroadcast(intent);

            // Thực hiện hành động chặn camera ngay lập tức
            if ("IN".equalsIgnoreCase(status)) {
                CameraBlocker.showOverlay(getApplicationContext());
            } else if ("OUT".equalsIgnoreCase(status)) {
                CameraBlocker.removeOverlay(getApplicationContext());
            }
        }
    }
}
