using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UI_Manager : MonoBehaviour
{
    [Header("------- UI Panel --------")]
    public GameObject getStartedPanel;
    public GameObject HomePanel;
    public GameObject loginPanel;
    public GameObject signupPanel;
    public GameObject Emergency_Panel;
    public GameObject Error_Panel;
    public GameObject Training_Panel;
    public GameObject Profile_Panel;
    public GameObject Quiz_Panel;
    public GameObject Congratulations_Panel;
    public GameObject FireSafetyVideos_Panel;
    public GameObject Loading_Panel;

    [Header("------- Texts --------")]
    public Text ErrorMessageText;
    public Text MessageText;
    public Toggle remmberMe;
    public Toggle Accept_Terms_Cond;
    private static UI_Manager _instance;

    public static UI_Manager Instance
    {
        get
        {
            _instance=FindAnyObjectByType<UI_Manager>();
            return _instance;
        }
    }
    void Start()
    {
        if (PlayerPrefs.HasKey("Rigester") && PlayerPrefs.GetInt("RemmberMe", 0) != 1)
        {
            ShowLogin(); Debug.LogError(".............1..........");
        } 
        else if (PlayerPrefs.HasKey("Rigester") && PlayerPrefs.GetInt("RemmberMe", 0) == 1)
        {
            ShowLoading(); Debug.LogError(".............2..........");
        }
        else
        {
            ShowGetStarted();
        }


    }

    public void ShowGetStarted()
    {

        EnableOrDisable_Panels(getStartedPanel.name);
    }

    public void ShowLogin()
    {

       
        EnableOrDisable_Panels(loginPanel.name);

    } 
    public void ShowLoading()
    {

       
        EnableOrDisable_Panels(Loading_Panel.name);

    }

    public void ShowSignup()
    {
     
        EnableOrDisable_Panels(signupPanel.name);
    } 
    public void Show_Emergency()
    {

        EnableOrDisable_Panels(Emergency_Panel.name);

    }
   

    public void LoadHomeScreen()
    {

        
        EnableOrDisable_Panels(HomePanel.name);
    }   
    public void Profile_Btn_Pressed()
    {

        
        EnableOrDisable_Panels(Profile_Panel.name);
    }   
    public void Training_Btn_Pressed()
    {

        EnableOrDisable_Panels(Training_Panel.name);
    }    
    public void Quiz_Btn_Pressed()
    {

        EnableOrDisable_Panels(Quiz_Panel.name);
    }

    public void EnableOrDisable_Panels(string name)
    {
        HomePanel.SetActive(HomePanel.name.Equals(name));
        getStartedPanel.SetActive(getStartedPanel.name.Equals(name));
        loginPanel.SetActive(loginPanel.name.Equals(name));
        signupPanel.SetActive(signupPanel.name.Equals(name));
        Emergency_Panel.SetActive(Emergency_Panel.name.Equals(name));
        Error_Panel.SetActive(Error_Panel.name.Equals(name));
        Training_Panel.SetActive(Training_Panel.name.Equals(name));
        Profile_Panel.SetActive(Profile_Panel.name.Equals(name));
        Quiz_Panel.SetActive(Quiz_Panel.name.Equals(name));
        FireSafetyVideos_Panel.SetActive(FireSafetyVideos_Panel.name.Equals(name));
        Loading_Panel.SetActive(Loading_Panel.name.Equals(name));
    }
    public void ShowTemporaryMessage(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(message));
    }

    System.Collections.IEnumerator ShowMessageRoutine(string message)
    {
        MessageText.text = message;
        Congratulations_Panel.SetActive(true);
        yield return new WaitForSeconds(2f);
        Congratulations_Panel.SetActive(false);
    }

    public void retry_btn_pressed()
    {
        Error_Panel.SetActive(false );
    }
    public void fireSafety_BtnPresed()
    {
        FireSafetyVideos_Panel.SetActive(true);
    }
}
