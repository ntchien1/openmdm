package com.example.mdm_mobile.common;

import android.content.Context;
import android.util.Log;

import com.microsoft.signalr.HubConnection;
import com.microsoft.signalr.HubConnectionBuilder;

import io.reactivex.rxjava3.core.Single;

public class SignalRClient {
    private static final String TAG = "SignalRClient";
    private HubConnection hubConnection;
    private Context context;
    private MessageCallback callback;

    public interface MessageCallback {
        void onMessage(String msg);
    }

    public SignalRClient(Context context, String serverUrl, String deviceToken) {
        this.context = context;

        hubConnection = HubConnectionBuilder.create(serverUrl)
                .withAccessTokenProvider(Single.defer(() -> Single.just(deviceToken)))
                .build();

        hubConnection.on("ReceiveMessage", (message) -> {
            Log.d(TAG, "Received message: " + message);
            if (callback != null) callback.onMessage(message);
        }, String.class);
    }

    public void setMessageCallback(MessageCallback callback) {
        this.callback = callback;
    }

    public void start() {
        hubConnection.start().subscribe(
                () -> Log.d(TAG, "SignalR connected"),
                error -> {
                    Log.e(TAG, "Connection failed", error);
                    reconnect();
                }
        );
    }

    public void stop() {
        if (hubConnection != null) hubConnection.stop();
    }

    private void reconnect() {
        new android.os.Handler(android.os.Looper.getMainLooper())
                .postDelayed(this::start, 5000);
    }
}
