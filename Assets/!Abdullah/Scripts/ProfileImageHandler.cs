using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;

public class ProfileImageHandler : MonoBehaviour
{
    [Header("UI Reference")]
    public RawImage profileImageUI; // Assign your UI RawImage here
    public TMP_InputField ChangeEmergencyContact_Number;
    private string savePath;

    private void Awake()
    {
        // Set path to save the image
        savePath = Path.Combine(Application.persistentDataPath, "profile.png");

        // Try loading saved profile picture
        LoadProfileImage();
    }
    private void OnEnable()
    {
        ChangeEmergencyContact_Number.text = PlayerPrefs.GetString("EmergencyContactNumber"); 
    }
    public void PickImageFromGallery()
    {
        NativeGallery.GetImageFromGallery((path) =>
        {
            if (path != null)
            {
                // Load selected image
                Texture2D texture = NativeGallery.LoadImageAtPath(path, 512);
                if (texture == null)
                {
                    Debug.LogError("Couldn't load texture from " + path);
                    return;
                }

                // Show in UI
                profileImageUI.texture = texture;

                // Save for future use
                SaveProfileImage(texture);
            }
        }, "Select a profile picture", "image/*");
    }

    private void SaveProfileImage(Texture2D texture)
    {
        try
        {
            byte[] bytes = texture.EncodeToPNG();
            File.WriteAllBytes(savePath, bytes);
            Debug.Log("Profile image saved at: " + savePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error saving profile image: " + e.Message);
        }
    }

    private void LoadProfileImage()
    {
        if (File.Exists(savePath))
        {
            byte[] bytes = File.ReadAllBytes(savePath);
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(bytes);
            profileImageUI.texture = texture;
            Debug.Log("Profile image loaded from: " + savePath);
        }
        else
        {
            Debug.Log("No saved profile image found");
        }
    }
}
