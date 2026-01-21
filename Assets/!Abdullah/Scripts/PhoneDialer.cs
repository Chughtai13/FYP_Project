using UnityEngine;

public class PhoneDialer : MonoBehaviour
{
    // Set this in the Inspector or dynamically in code
    public string phoneNumber = "+1234567890";

    // Call this method on button click
    public void OpenDialer(int Number)
    {
#if UNITY_ANDROID || UNITY_IOS
        string telURL = "tel:" + Number;
        Application.OpenURL(telURL);
#else
        Debug.Log("Dialer is only supported on Android and iOS devices.");
#endif
    }
}
