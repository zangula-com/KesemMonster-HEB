using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class UISettingsController : UIPauseController
{
    //	public Image ProfileIcon;

    public Button LoginButton;
    public Button LogoutButton;

    public Sprite logoutConfirmationSprite;


    [Header("Debug")]
    public GameObject DebugPanel;
    public Dropdown DebugEnvironment;
    public Text UserNameText;
    public Toggle LogToggle;
    public Toggle SkipSubscriptionToggle;
    public Toggle xApiActiveToggle;


    bool isRealoadMapNedded;

    void OnEnable()
    {
        updateLoginButton();

        transform.SetAsLastSibling();

        //addDebugPanel();

        ChangeMusicButtonColor();
        ChangeSoundButtonColor();
    }

    void updateLoginButton()
    {

        //		#if UNITY_WEBGL
        //			LoginButton.gameObject.SetActive (false);
        //			LogoutButton.gameObject.SetActive (true);
        //			LogoutButton.interactable = true;
        //		#else

        if (string.IsNullOrEmpty(UsersController.Instance.UserId) || UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId))
        {
            LoginButton.gameObject.SetActive(true);
            LogoutButton.gameObject.SetActive(false);
            LoginButton.interactable = true;
        }
        else
        {
            LoginButton.gameObject.SetActive(false);
            LogoutButton.gameObject.SetActive(true);
            LogoutButton.interactable = true;
        }
        //		#endif
    }

    public void ShowParentReport()
    {
        SceneController.Instance.LoadScene("ParentScreen");
    }

    public void onLoginClick()
    {
        showMemberShipPopup();
    }

    public void onLogoutClick()
    {
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanConfirm") as GameObject, popupsHolder);

        UIConfirmationPopup psc = popup.GetComponent<UIConfirmationPopup>();
        psc.alternativeTitle = logoutConfirmationSprite;
        psc.onConfirm = onLogout;
        psc.init();
    }

    public void onLogout()
    {
        xAPIController.Instance.addExitEvent();

        UsersController.Instance.logout();

        isRealoadMapNedded = true;
        showMemberShipPopup();
        updateLoginButton();
    }

    void showMemberShipPopup()
    {
#if UNITY_WEBGL
		GameObject popup = Instantiate(Resources.Load ("Gameplay/Popups/PopupPanWebMemb") as GameObject, popupsHolder);
#else
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanMobileMem") as GameObject, popupsHolder);
#endif
        UIPopupMembership upm = popup.GetComponent<UIPopupMembership>();
        upm.init();
        upm.onSucsess = onLoginSucsess;
    }

    void showLoginPopup()
    {
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanLogin") as GameObject, transform.parent);

        UILoginPanel ulp = popup.GetComponent<UILoginPanel>();
        ulp.OnSuccess = onLoginSucsess;
    }

    void onLoginSucsess()
    {
        BackToMap();
    }


    public void Close()
    {
        if (isRealoadMapNedded)
        {
            BackToMap();
        }
        else
        {
            UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel>();
            if (pop != null)
            {
                pop.PopOut(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    void addDebugPanel()
    {
        if (DebugPanel)
        {
            DebugPanel.gameObject.SetActive(GameAssets.Instance.DEBUG_ACTIVE);

            if (GameAssets.Instance.DEBUG_ACTIVE)
            {
                if (LogToggle)
                {
                    LogToggle.isOn = GameAssets.Instance.DEBUG_LOG_ACTIVE;
                }

                if (SkipSubscriptionToggle)
                {
                    SkipSubscriptionToggle.isOn = GameAssets.Instance.DEBUG_SKIP_SUBSCRIPTION;
                }

                if (xApiActiveToggle)
                {
                    xApiActiveToggle.isOn = GameAssets.Instance.xApi_active;
                }

                if (DebugEnvironment != null)
                {
                    DebugEnvironment.ClearOptions();

                    DebugEnvironment.options.Add(new Dropdown.OptionData(GameAssets.Environment.testing.ToString()));
                    DebugEnvironment.options.Add(new Dropdown.OptionData(GameAssets.Environment.prod.ToString()));
                    DebugEnvironment.options.Add(new Dropdown.OptionData(GameAssets.Environment.dev.ToString()));

                    DebugEnvironment.value = (int)GameAssets.Instance.AppEnvironment;
                    DebugEnvironment.RefreshShownValue();
                }

                if (UserNameText != null)
                {
                    if (UsersController.Instance.UserTO != null && !string.IsNullOrEmpty(UsersController.Instance.UserTO.displayName))
                    {
                        UserNameText.text = UsersController.Instance.UserTO.displayName;
                    }
                    else if (UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId) && UsersController.Instance.IsPurchase == true)
                    {
                        UserNameText.text = "Buying User";
                    }
                    else
                    {
                        UserNameText.text = SaveStatController.GuestUserId;
                    }
                }
            }
        }
    }

    public void onEnvironmentChange()
    {
        GameAssets.Environment e = (GameAssets.Environment)Enum.Parse(typeof(GameAssets.Environment), DebugEnvironment.options[DebugEnvironment.value].text);
        xAPIController.Instance.loadXML();

        if (GameAssets.Instance.AppEnvironment != e)
        {
            GameAssets.Instance.AppEnvironment = e;
            UsersController.Instance.UserId = string.Empty;
            UsersController.Instance.UserTO = null;

            SceneController.Instance.LoadScene("SplashScreen");
        }
    }

    public void OnClearUserData()
    {
        if (GameAssets.Instance.DEBUG_ACTIVE)
        {
            UsersController.Instance.clearUserData();
            SaveStatController.Instance.UserPassword = string.Empty;
            SaveStatController.Instance.SchoolId = string.Empty;

            isRealoadMapNedded = true;
            Close();
        }
    }

    public void OnAddAllMonsters()
    {
        if (GameAssets.Instance.DEBUG_ACTIVE)
        {


        }
    }

    public void ShowLogClick()
    {
        if (LogToggle != null)
        {
            GameAssets.Instance.DEBUG_LOG_ACTIVE = LogToggle.isOn;
        }
    }

    public void SkipSubscriptionClick()
    {
        if (SkipSubscriptionToggle != null)
        {
            GameAssets.Instance.DEBUG_SKIP_SUBSCRIPTION = SkipSubscriptionToggle.isOn;
        }
    }

    public void xApiActiveClick()
    {
        if (xApiActiveToggle != null)
        {
            GameAssets.Instance.xApi_active = xApiActiveToggle.isOn;
        }
    }


}
