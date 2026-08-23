package com.example.mdm_mobile.common;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.Service;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.Build;
import android.os.IBinder;
import android.util.Log;

import androidx.core.app.NotificationCompat;

import com.example.mdm_mobile.R;

public class MDMService extends Service {
    private static final String TAG = "MDMService";
    public static final String ACTION_STATUS_CHANGED = "com.example.mdm_mobile.ACTION_STATUS_CHANGED";
    public static final String EXTRA_STATUS = "extra_status";
    private static final String CHANNEL_ID = "MDM_SERVICE_CHANNEL";
    private static final String BASE_URL = "http://10.0.2.2:5216/mdmhub";
    
    private SignalRClient signalRClient;

    @Override
    public void onCreate() {
        super.onCreate();
        Log.d(TAG, "MDMService created");
        createNotificationChannel();
        startForeground(1, getNotification(getString(R.string.mdm_service_notification_content)));
    }

    private void createNotificationChannel() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            NotificationChannel serviceChannel = new NotificationChannel(
                    CHANNEL_ID,
                    getString(R.string.mdm_service_channel_name),
                    NotificationManager.IMPORTANCE_LOW
            );
            NotificationManager manager = getSystemService(NotificationManager.class);
            if (manager != null) {
                manager.createNotificationChannel(serviceChannel);
            }
        }
    }

    private Notification getNotification(String contentText) {
        return new NotificationCompat.Builder(this, CHANNEL_ID)
                .setContentTitle(getString(R.string.mdm_service_notification_title))
                .setContentText(contentText)
                .setSmallIcon(R.mipmap.ic_launcher)
                .build();
    }

    @Override
    public int onStartCommand(Intent intent, int flags, int startId) {
        Log.d(TAG, "MDMService started");

        if (signalRClient != null) {
            return START_STICKY;
        }

        SharedPreferences prefs = getSharedPreferences("MDM_PREFS", MODE_PRIVATE);
        String token = prefs.getString("FCM_TOKEN", "");
        if (token.isEmpty()) {
            Log.e(TAG, "No FCM token found, cannot connect SignalR");
            return START_STICKY;
        }

        signalRClient = new SignalRClient(getApplicationContext(),
                BASE_URL, token);

        // Callback xử lý message IN/OUT
        signalRClient.setMessageCallback(msg -> {
            Log.d(TAG, "SignalR message received: " + msg);
            if ("IN".equalsIgnoreCase(msg)) {
                CameraBlocker.showOverlay(getApplicationContext());
            } else if ("OUT".equalsIgnoreCase(msg)) {
                CameraBlocker.removeOverlay(getApplicationContext());
            }
            
            // Gửi broadcast về MainActivity
            Intent broadcastIntent = new Intent(ACTION_STATUS_CHANGED);
            broadcastIntent.putExtra(EXTRA_STATUS, msg);
            sendBroadcast(broadcastIntent);
        });

        signalRClient.start();

        return START_STICKY;
    }

    @Override
    public void onDestroy() {
        super.onDestroy();
        Log.d(TAG, "MDMService destroyed");
        if (signalRClient != null) {
            signalRClient.stop();
        }
    }

    @Override
    public IBinder onBind(Intent intent) {
        return null; // Service không bind
    }
}
