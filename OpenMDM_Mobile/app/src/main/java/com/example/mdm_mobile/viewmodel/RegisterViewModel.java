package com.example.mdm_mobile.viewmodel;

import android.app.Application;
import android.content.Context;
import android.content.SharedPreferences;
import android.util.Log;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.example.mdm_mobile.R;
import com.example.mdm_mobile.common.ApiClient;
import com.google.firebase.messaging.FirebaseMessaging;

public class RegisterViewModel extends AndroidViewModel {
    private static final String TAG = "RegisterViewModel";

    private final MutableLiveData<String> _fcmToken = new MutableLiveData<>("");
    public final LiveData<String> fcmToken = _fcmToken;

    private final MutableLiveData<Boolean> _registrationSuccess = new MutableLiveData<>();
    public final LiveData<Boolean> registrationSuccess = _registrationSuccess;

    private final MutableLiveData<String> _error = new MutableLiveData<>();
    public final LiveData<String> error = _error;

    public RegisterViewModel(@NonNull Application application) {
        super(application);
        fetchFcmToken();
    }

    public void fetchFcmToken() {
        try {
            FirebaseMessaging.getInstance().getToken()
                    .addOnCompleteListener(task -> {
                        if (!task.isSuccessful()) {
                            Log.w(TAG, "Fetching FCM registration token failed", task.getException());
                            _error.setValue(getApplication().getString(R.string.error_fetch_fcm_token));
                            return;
                        }
                        String token = task.getResult();
                        _fcmToken.setValue(token);
                    });
        } catch (IllegalStateException e) {
            Log.e(TAG, "Firebase not initialized: " + e.getMessage());
            _error.setValue("Firebase chưa được cấu hình (thiếu google-services.json)");
            _fcmToken.setValue("MOCK_TOKEN_FOR_TESTING");
        }
    }

    public void register(String name, String code) {
        String token = _fcmToken.getValue();
        if (name.isEmpty() || code.isEmpty() || token == null || token.isEmpty()) {
            _error.setValue(getApplication().getString(R.string.error_missing_info));
            return;
        }

        ApiClient.registerDevice(name, code, token, new ApiClient.ApiCallback() {
            @Override
            public void onSuccess() {
                saveToPrefs(name, code, token);
                _registrationSuccess.postValue(true);
            }

            @Override
            public void onError(String errorMsg) {
                _error.postValue(String.format(getApplication().getString(R.string.error_registration_failed), errorMsg));
            }
        });
    }

    private void saveToPrefs(String name, String code, String token) {
        SharedPreferences prefs = getApplication().getSharedPreferences("MDM_PREFS", Context.MODE_PRIVATE);
        prefs.edit()
                .putString("EMPLOYEE_NAME", name)
                .putString("EMPLOYEE_CODE", code)
                .putString("FCM_TOKEN", token)
                .apply();
    }
}
