using UnityEngine;
using UnityEngine.Android;

public class PermissionRequester : MonoBehaviour
{
    void Start()
    {
#if UNITY_ANDROID
        // -------- LOCATION PERMISSION --------
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);
        }

        // -------- SMS PERMISSION --------
        // Android doesn't provide predefined constant for SEND_SMS, so we write it manually.
        const string SEND_SMS = "android.permission.SEND_SMS";

        if (!Permission.HasUserAuthorizedPermission(SEND_SMS))
        {
            Permission.RequestUserPermission(SEND_SMS);
        }
#endif
    }
}
