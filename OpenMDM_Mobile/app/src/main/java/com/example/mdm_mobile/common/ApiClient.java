package com.example.mdm_mobile.common;

import android.util.Log;

import org.json.JSONObject;

import java.io.OutputStream;
import java.net.HttpURLConnection;
import java.net.URL;

public class ApiClient {
    private static final String TAG = "ApiClient";
    private static final String BASE_URL = "https://mdm-api.ddns.net/api"; // đổi thành URL server của bạn

    public interface ApiCallback {
        void onSuccess();
        void onError(String error);
    }

    // Đăng ký thiết bị với server
    public static void registerDevice(String employeeName, String employeeCode, String fcmToken, ApiCallback callback) {
        new Thread(() -> {
            try {
                URL url = new URL(BASE_URL + "/mdm/register-device");
                HttpURLConnection conn = (HttpURLConnection) url.openConnection();
                conn.setRequestMethod("POST");
                conn.setRequestProperty("Content-Type", "application/json");
                conn.setDoOutput(true);

                JSONObject json = new JSONObject();
                json.put("fullName", employeeName);
                json.put("employeeId", employeeCode);
                json.put("deviceId", fcmToken);
                json.put("deviceModel", "IPHONE");

                OutputStream os = conn.getOutputStream();
                os.write(json.toString().getBytes("UTF-8"));
                os.close();

                int responseCode = conn.getResponseCode();
                Log.d(TAG, "Register device response: " + responseCode);

                if (responseCode == 200 || responseCode == 201) {
                    if (callback != null) callback.onSuccess();
                } else {
                    if (callback != null) callback.onError("Server returned code: " + responseCode);
                }

                conn.disconnect();
            } catch (Exception e) {
                Log.e(TAG, "Error registering device", e);
                if (callback != null) callback.onError(e.getMessage());
            }
        }).start();
    }
}
