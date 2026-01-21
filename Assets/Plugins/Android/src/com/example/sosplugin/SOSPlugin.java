package com.example.sosplugin;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;

public class SOSPlugin {

    public static void sendSMS(Activity activity, String phone, String message) {

        Intent smsIntent = new Intent(Intent.ACTION_VIEW);
        smsIntent.setData(Uri.parse("sms:" + phone));
        smsIntent.putExtra("sms_body", message);

        activity.startActivity(smsIntent);
    }
}
