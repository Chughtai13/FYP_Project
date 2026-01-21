using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Firebase;
using Firebase.Auth;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
public class FirebaseAuthManager : MonoBehaviour
{
    // Firebase variable
    [Header("Firebase")]
    public DependencyStatus dependencyStatus;
    public FirebaseAuth auth;
    public FirebaseUser user;

    // Login Variables
    [Space]
    [Header("Login")]
    public TMP_InputField emailLoginField;
    public TMP_InputField passwordLoginField;

    // Registration Variables
    [Space]
    [Header("Registration")]
    public TMP_InputField nameRegisterField;
    public TMP_InputField emailRegisterField;
    public TMP_InputField EmergencyContatNumber;
    public TMP_InputField passwordRegisterField;
    public TMP_InputField confirmPasswordRegisterField;


    [Header("Change Password")]
    public TMP_InputField currentPasswordField;
    public TMP_InputField newPasswordField;
    public TMP_InputField confirmNewPasswordField;
    public TMP_InputField ChangeEmergencyContact_Number;
    public TMP_InputField Name_InProfile;


    private void Start()
    {
        StartCoroutine(CheckAndFixDependenciesAsync());

       
    }
    IEnumerator CheckAndFixDependenciesAsync()
    {
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(()=>dependencyTask.IsCompleted);
        dependencyStatus = dependencyTask.Result;

        if (dependencyStatus == DependencyStatus.Available)
        {
            InitializeFirebase();
            yield return new WaitForEndOfFrame();
            if (PlayerPrefs.GetInt("RemmberMe",0)==1)
            {
                StartCoroutine (checkForAutoLogin());
               

            }
            else if (PlayerPrefs.HasKey("Rigester"))
            {
                UI_Manager.Instance?.ShowLogin();
            }
            else
            {
                UI_Manager.Instance?.ShowGetStarted();
            

            }


            Name_InProfile.text = user.DisplayName;
            ChangeEmergencyContact_Number.text = PlayerPrefs.GetString("EmergencyContactNumber", EmergencyContatNumber.text);
            Debug.LogError("E_Number " + PlayerPrefs.GetString("EmergencyContactNumber", EmergencyContatNumber.text));
        }
        else
        {
            Debug.LogError("Could not resolve all firebase dependencies: " + dependencyStatus);
        }
    }
    void InitializeFirebase()
    {
        //Set the default instance object
        auth = FirebaseAuth.DefaultInstance;

        auth.StateChanged += AuthStateChanged;
        AuthStateChanged(this, null);
    }
    IEnumerator checkForAutoLogin()
    {
        if(user != null)
        {
            var reloadUserTask =user.ReloadAsync();
            yield return new WaitUntil(()=>reloadUserTask.IsCompleted);

            AutoLogin();

        }
        else
        {
            UI_Manager.Instance?.ShowLogin();
          
        }
    }
    void AutoLogin()
    {
        if(user != null)
        {
            UI_Manager.Instance?.LoadHomeScreen();
        }
        else
        {
            UI_Manager.Instance?.ShowLogin();
           
        }
    }
    
    // Track state changes of the auth object.
    void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        if (auth.CurrentUser != user)
        {
            bool signedIn = user != auth.CurrentUser && auth.CurrentUser != null;

            if (!signedIn && user != null)
            {
                Debug.Log("Signed out " + user.UserId);
            }

            user = auth.CurrentUser;

            if (signedIn)
            {
                Debug.Log("Signed in " + user.UserId);
            }
        }
    }

    public void Login()
    {
        StartCoroutine(LoginAsync(emailLoginField.text, passwordLoginField.text));
    }

    private IEnumerator LoginAsync(string email, string password)
    {
        var loginTask = auth.SignInWithEmailAndPasswordAsync(email, password);

        yield return new WaitUntil(() => loginTask.IsCompleted);

        if (loginTask.Exception != null)
        {
            Debug.LogError(loginTask.Exception);

            FirebaseException firebaseException = loginTask.Exception.GetBaseException() as FirebaseException;
            AuthError authError = (AuthError)firebaseException.ErrorCode;


            string failedMessage = "Login Failed! Because ";

            switch (authError)
            {
                case AuthError.InvalidEmail:
                    failedMessage += "Email is invalid";
                    break;
                case AuthError.WrongPassword:
                    failedMessage += "Wrong Password";
                    break;
                case AuthError.MissingEmail:
                    failedMessage += "Email is missing";
                    break;
                case AuthError.MissingPassword:
                    failedMessage += "Password is missing";
                    break;
                default:
                    failedMessage = "Login Failed";
                    break;
            }

            Debug.Log(failedMessage);
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = failedMessage;
        }
        else
        {
            user = loginTask.Result.User;

            Debug.LogFormat("{0} You Are Successfully Logged In", user.DisplayName);
            UI_Manager.Instance.ShowTemporaryMessage( " You Are Successfully Logged In "+user.DisplayName);
            //References.userName = user.DisplayName; //Abd
            UI_Manager.Instance?.LoadHomeScreen();

            if (UI_Manager.Instance.remmberMe.isOn)
            {
                PlayerPrefs.SetInt("RemmberMe", 1);
            }
            //UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }

    public void Register()
    {
        if (UI_Manager.Instance.Accept_Terms_Cond.isOn)
        {

            StartCoroutine(RegisterAsync(nameRegisterField.text, emailRegisterField.text, passwordRegisterField.text, confirmPasswordRegisterField.text));

        }
        else
        {
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Please check Terms & Condition";
        }
    }

    private IEnumerator RegisterAsync(string name, string email, string password, string confirmPassword)
    {
        if (name == "")
        {
            Debug.LogError("User Name is empty");
            
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "User Name is empty";
        }
        else if (email == "")
        {
            Debug.LogError("email field is empty");
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Email field is empty";
        }
        else if (passwordRegisterField.text != confirmPasswordRegisterField.text)
        {
            Debug.LogError("Password does not match");
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Password does not match";
        }
        else
        {
            var registerTask = auth.CreateUserWithEmailAndPasswordAsync(email, password);

            yield return new WaitUntil(() => registerTask.IsCompleted);

            if (registerTask.Exception != null)
            {
                Debug.LogError(registerTask.Exception);

                FirebaseException firebaseException = registerTask.Exception.GetBaseException() as FirebaseException;
                AuthError authError = (AuthError)firebaseException.ErrorCode;

                string failedMessage = "Registration Failed! Becuase ";
                switch (authError)
                {
                    case AuthError.InvalidEmail:
                        failedMessage += "Email is invalid";
                        break;
                    case AuthError.EmailAlreadyInUse:
                        failedMessage += "This email is already in use. Please try another one.";
                        break;
                    case AuthError.WrongPassword:
                        failedMessage += "Wrong Password";
                        break;
                    case AuthError.WeakPassword: 
                        failedMessage += "Password is too weak (must be at least 6 characters)";
                        break;
                    case AuthError.MissingEmail:
                        failedMessage += "Email is missing";
                        break;
                    case AuthError.MissingPassword:
                        failedMessage += "Password is missing";
                        break;
                    default:
                        failedMessage = "Registration Failed";
                        break;
                }
                UI_Manager.Instance.Error_Panel.SetActive(true);
                UI_Manager.Instance.ErrorMessageText.text = failedMessage;
                Debug.Log(failedMessage);
            }
            else
            {
                // Get The User After Registration Success
                user = registerTask.Result.User;

                UserProfile userProfile = new UserProfile { DisplayName = name };

                var updateProfileTask = user.UpdateUserProfileAsync(userProfile);

                yield return new WaitUntil(() => updateProfileTask.IsCompleted);

                if (updateProfileTask.Exception != null)
                {
                    // Delete the user if user update failed
                    user.DeleteAsync();

                    Debug.LogError(updateProfileTask.Exception);

                    FirebaseException firebaseException = updateProfileTask.Exception.GetBaseException() as FirebaseException;
                    AuthError authError = (AuthError)firebaseException.ErrorCode;


                    string failedMessage = "Profile update Failed! Becuase ";
                    switch (authError)
                    {
                        case AuthError.InvalidEmail:
                            failedMessage += "Email is invalid";
                            break;
                        case AuthError.WrongPassword:
                            failedMessage += "Wrong Password";
                            break;
                        case AuthError.MissingEmail:
                            failedMessage += "Email is missing";
                            break;
                        case AuthError.MissingPassword:
                            failedMessage += "Password is missing";
                            break;
                        default:
                            failedMessage = "Profile update Failed";
                            break;
                    }

                    Debug.Log(failedMessage);

                }
                else
                {
                    Debug.LogError("Registration Sucessful Welcome " + user.DisplayName );
                    PlayerPrefs.SetString("EmergencyContactNumber",EmergencyContatNumber.text);
                    UI_Manager.Instance?.ShowLogin();//Abd
                    UI_Manager.Instance.ShowTemporaryMessage("Registration Sucessful Welcome " + user.DisplayName);
                    PlayerPrefs.SetInt("Rigester",1);

                    Name_InProfile.text = user.DisplayName;
                    ChangeEmergencyContact_Number.text = PlayerPrefs.GetString("EmergencyContactNumber", EmergencyContatNumber.text);


                }
            }
        }
    }

    public void Logout()
    {
        Firebase.Auth.FirebaseAuth.DefaultInstance.SignOut();
        Debug.Log("User has been logged out.");

        // Optional: Clear PlayerPrefs or reset game state
        PlayerPrefs.DeleteKey("Rigester"); // if you set this on login/register

        // Show login UI or go back to main menu
        UI_Manager.Instance.ShowLogin();
        SceneManager.LoadScene(0);
    }


    public void ChangePassword()
    {
        StartCoroutine(ChangePasswordAsync(
            currentPasswordField.text,
            newPasswordField.text,
            confirmNewPasswordField.text));
    }

    private IEnumerator ChangePasswordAsync(string currentPassword, string newPassword, string confirmNewPassword)
    {
        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
        {
            //UI_Manager.Instance.ShowTemporaryMessage("Please fill all password fields.");
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Please fill all password fields.";
            yield break;
        }

        if (newPassword != confirmNewPassword)
        {
            //UI_Manager.Instance.ShowTemporaryMessage("New passwords do not match.");
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "New passwords do not match.";
            yield break;
        }

        string email = auth.CurrentUser.Email;
        Credential credential = EmailAuthProvider.GetCredential(email, currentPassword);

        var reauthTask = auth.CurrentUser.ReauthenticateAsync(credential);
        yield return new WaitUntil(() => reauthTask.IsCompleted);

        if (reauthTask.Exception != null)
        {
            FirebaseException ex = reauthTask.Exception.GetBaseException() as FirebaseException;
            AuthError error = (AuthError)ex.ErrorCode;

            string message = "Reauthentication failed: ";
            if (error == AuthError.WrongPassword)
                message += "Wrong current password.";
            else
                message += "Please try again.";

            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = message;
            //UI_Manager.Instance.ShowTemporaryMessage(message);
            yield break;
        }

        var updatePassTask = auth.CurrentUser.UpdatePasswordAsync(newPassword);
        yield return new WaitUntil(() => updatePassTask.IsCompleted);

        if (updatePassTask.Exception != null)
        {
            FirebaseException ex = updatePassTask.Exception.GetBaseException() as FirebaseException;
            AuthError error = (AuthError)ex.ErrorCode;

            string message = "Password update failed: ";
            if (error == AuthError.WeakPassword)
                message += "New password is too weak. Minimum 6 characters.";
            else
                message += "Please try again.";

            //UI_Manager.Instance.ShowTemporaryMessage(message);
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = message;
        }
        else
        {
            UI_Manager.Instance.ShowTemporaryMessage("Password changed successfully.");
            Logout();

        }
    }
    public void UpdateProfileInfo()
    {
        StartCoroutine(UpdateProfileInfoAsync(
            Name_InProfile.text,
            ChangeEmergencyContact_Number.text));
    }

    private IEnumerator UpdateProfileInfoAsync(string newName, string newEmergencyNumber)
    {
        // ----------- VALIDATION -----------
        if (string.IsNullOrEmpty(newName))
        {
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Name cannot be empty.";
            yield break;
        }

        if (string.IsNullOrEmpty(newEmergencyNumber))
        {
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "Emergency Contact Number cannot be empty.";
            yield break;
        }

        if (user == null)
        {
            UI_Manager.Instance.Error_Panel.SetActive(true);
            UI_Manager.Instance.ErrorMessageText.text = "No user is logged in.";
            yield break;
        }

        bool changeMade = false;

        // ----------- CHECK + UPDATE NAME -----------
        if (user.DisplayName != newName)
        {
            UserProfile profile = new UserProfile { DisplayName = newName };
            var updateTask = user.UpdateUserProfileAsync(profile);

            yield return new WaitUntil(() => updateTask.IsCompleted);

            if (updateTask.Exception != null)
            {
                UI_Manager.Instance.Error_Panel.SetActive(true);
                UI_Manager.Instance.ErrorMessageText.text = "Failed to update name. Try again.";
                yield break;
            }

            changeMade = true;
            Debug.Log("Name Updated to: " + newName);
        }

        // ----------- CHECK + UPDATE EMERGENCY NUMBER -----------
        string oldEmergencyNumber = PlayerPrefs.GetString("EmergencyContactNumber", "");

        if (oldEmergencyNumber != newEmergencyNumber)
        {
            PlayerPrefs.SetString("EmergencyContactNumber", newEmergencyNumber);
            changeMade = true;

            Debug.Log("Emergency Contact Updated to: " + newEmergencyNumber);
        }

        // ----------- FINAL RESULT -----------
        if (changeMade)
        {
            UI_Manager.Instance.ShowTemporaryMessage("Profile updated successfully.");
        }
        else
        {
            UI_Manager.Instance.ShowTemporaryMessage("No changes found.");
        }

        // Update UI instant
        Name_InProfile.text = newName;
        ChangeEmergencyContact_Number.text = newEmergencyNumber;
    }


}
