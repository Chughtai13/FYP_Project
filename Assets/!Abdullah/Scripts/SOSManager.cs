using UnityEngine;

public class SOSManager : MonoBehaviour
{
    public string emergencyPhone = "+923001234567"; // Your emergency number

    public void SendSOS()
    {
        if (!LocationServiceHandler.Instance.locationReady)
        {
            Debug.Log("Location not ready yet!");
            Debug.Log("GPS Status: " + Input.location.status);

            return;
        }
        emergencyPhone = PlayerPrefs.GetString("EmergencyContactNumber", "+923001234567");

        string mapsUrl = "https://www.google.com/maps/?q="
                        + LocationServiceHandler.Instance.latitude + ","
                        + LocationServiceHandler.Instance.longitude;

        string message = "SOS! I need help. My location: " + mapsUrl;

#if UNITY_ANDROID
        AndroidJavaClass unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject activity = unity.GetStatic<AndroidJavaObject>("currentActivity");

        AndroidJavaClass javaClass = new AndroidJavaClass("com.example.sosplugin.SOSPlugin");
        javaClass.CallStatic("sendSMS", activity, emergencyPhone, message);
#endif
    }
}
