using System;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupMembership : MonoBehaviour
{
    public Action onSucsess;
    public Action onFail;

    [Header("Buttons\n")]
    public Button ButtonLogin;
    public Button ButtonLoginIDM;
    public Button ButtonBuy;
    public Button ButtonRestore;
    public Button ButtonPlayFree;


    private GameObject idmLoginGO;
    private bool _isGuestAllow;
    private UILoadingPopup loadingScreen;

    [SerializeField] GameObject PopupPanelLogin = null;
    [SerializeField] GameObject popupPanLoad = null;
    [SerializeField] GameObject popupPanNoSub = null;

    [SerializeField] GameObject popupPanParentalGate = null;
    /*
        [Header("Buttons\n")]
        public GameObject Buttons_AppSplash;
        public GameObject Buttons_AppInside;


        [Header("Run Time")]
        public MembershipPanelType currentPanelType = MembershipPanelType.NONE;

    */


    void Awake()
    {
#if UNITY_ANDROID
        if (ButtonRestore != null)
        {
            ButtonRestore.gameObject.SetActive(false);
        }
#endif
#if UNITY_WEBGL
		if (ButtonBuy != null) {
			ButtonBuy.enabled = false;
		}
		if(ButtonRestore != null) {
			ButtonRestore.gameObject.SetActive(false);
		}
		if (ButtonLoginIDM != null) {
			ButtonLoginIDM.enabled = false;
		}
#endif

        if (ButtonBuy != null)
        {
            if (UsersController.Instance.IsPurchase)
            {
                ButtonBuy.interactable = false;
            }
        }

    }

    // Use this for initialization
    void Start()
    {

    }

    void OnEnable()
    {
        /*
                if (Buttons_AppSplash != null) {
                    Buttons_AppSplash.SetActive (false);
                }
                if (Buttons_AppInside != null) {
                    Buttons_AppInside.SetActive (false);
                }
        */
    }

    void OnDisable()
    {
        //		Destroy (idmLoginGO);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void init(bool isGuestAllow = true)
    {
        _isGuestAllow = isGuestAllow;
        setButtonsInteractable(true);
        /*
                if (currentPanelType == MembershipPanelType.App_Inside) {
                    Buttons_AppInside.SetActive (true);
                } else if (currentPanelType == MembershipPanelType.App_Splash) {
                    Buttons_AppSplash.SetActive (true);
                }
        */
    }

    public void OnLoginClick()
    {
        setButtonsInteractable(false);
        NetworkController.Instance.CheckNetwork(tryToLogin, string.Empty, true);
    }


    void setButtonsInteractable(bool interactable)
    {
        if (ButtonLogin) ButtonLogin.interactable = interactable;
        if (ButtonLoginIDM) ButtonLoginIDM.interactable = interactable;

        if (ButtonBuy)
        {
            if (UsersController.Instance.IsPurchase)
            {
                ButtonBuy.interactable = false;
            }
            else
            {
                ButtonBuy.interactable = interactable;
            }
        }

        if (ButtonRestore) ButtonRestore.interactable = interactable;
        if (ButtonPlayFree) ButtonPlayFree.interactable = (_isGuestAllow == true) ? interactable : false;
    }

    void tryToLogin(bool isNetwork)
    {
        setButtonsInteractable(true);

#if UNITY_WEBGL && !UNITY_EDITOR
			LoginHelper.WebLogin(onWebLogin);
#else
        if (isNetwork)
        {
            GameObject popup = Instantiate(PopupPanelLogin, transform.parent);
            // GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanLogin") as GameObject, transform.parent);

            UILoginPanel ulp = popup.GetComponent<UILoginPanel>();
            ulp.OnSuccess = onSucsess;
        }
#endif
    }

    void onWebLogin(LoginErrors err)
    {
        if (err == LoginErrors.None)
        {
            if (onSucsess != null) { onSucsess(); }
            onClose();
        }
        else if (err == LoginErrors.Subscription)
        {
            ShowNoSubscriptionPopup();
        }
        else
        {
            onClose();
        }
    }

    public void OnPurchaseClick()
    {
        GameObject goLoader = Instantiate(popupPanParentalGate, transform.parent);
        UIPopupParentalGate parentalGate = goLoader.GetComponent<UIPopupParentalGate>();

        parentalGate.onFail = onFail;
        parentalGate.onSucsess = OnPurchase;
    }

    void OnPurchase()
    {
        InAppConnector.Instance.onPurchaseSucsess += onPurchaseSucsess;
        InAppConnector.Instance.onPurchaseFail += onPurchaseFail;

        InAppConnector.Instance.purchase();
    }

    void onPurchaseSucsess()
    {
        InAppConnector.Instance.onPurchaseSucsess -= onPurchaseSucsess;
        InAppConnector.Instance.onPurchaseFail -= onPurchaseFail;

        if (onSucsess != null)
        {
            onSucsess();
        }
    }

    void onPurchaseFail()
    {
        InAppConnector.Instance.onPurchaseSucsess -= onPurchaseSucsess;
        InAppConnector.Instance.onPurchaseFail -= onPurchaseFail;

        if (onFail != null)
        {
            onFail();
        }
    }

    public void OnRestoreClick()
    {
        InAppConnector.Instance.onRestoreSucsess += onRestoreSucsess;
        InAppConnector.Instance.onRestoreFail += onRestoreFail;

        InAppConnector.Instance.restore();
    }

    void onRestoreSucsess()
    {
        InAppConnector.Instance.onRestoreSucsess -= onRestoreSucsess;
        InAppConnector.Instance.onRestoreFail -= onRestoreFail;

        onClose();
    }

    void onRestoreFail()
    {
        InAppConnector.Instance.onRestoreSucsess -= onRestoreSucsess;
        InAppConnector.Instance.onRestoreFail -= onRestoreFail;

        onClose();
    }


    public void OnGuestClick()
    {
        LoggerUtils.LogMessage("[UIPopupMembership].OnGuestClick - 10");/////////////////

        UsersController.Instance.UserId = SaveStatController.GuestUserId;
        LoggerUtils.LogMessage("[UIPopupMembership].OnGuestClick -20");/////////////////
        if (onFail != null)
        {
            LoggerUtils.LogMessage("[UIPopupMembership].OnGuestClick - 30");/////////////////
            onFail();
        }

        LoggerUtils.LogMessage("[UIPopupMembership].OnGuestClick - 40");/////////////////
        onClose();
    }

    public void OnLoginIDMClick()
    {
        setButtonsInteractable(false);
        NetworkController.Instance.CheckNetwork(tryToLoginIDM, GameAssets.URL_IDM, true);
    }



    void tryToLoginIDM(bool isNetwork)
    {
        setButtonsInteractable(true);
        if (isNetwork)
        {
            ShowLoadingScreen();
            idmLoginGO = IDMLoginHelper.Login(OnLoginIDMCallBack);
        }
    }

    void OnLoginIDMCallBack(LoginErrors result)
    {
        HideLoadingScreen();
        if (result == LoginErrors.None)
        {
            if (onSucsess != null)
            {
                onSucsess();
            }
            onClose();
        }
        else if (result == LoginErrors.Subscription)
        {
            ShowNoSubscriptionPopup();
        }
        else
        {
            onClose();
        }
    }

    public void onClose()
    {
        HideLoadingScreen();
        UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel>();
        //		pop.doDestroyOnDone = true;
        pop.PopOut(true);

        //		Destroy (gameObject);
    }


    void ShowNoSubscriptionPopup()
    {
        GameObject popupGO;
        GameObject go = GameObject.Find("Canvas");
        if (go != null)
        {
            popupGO = Instantiate(popupPanNoSub, go.transform);
            UIErrorAlertPopup uins = popupGO.GetComponent<UIErrorAlertPopup>();
            if (uins != null)
            {
                uins.doLogut = true;
            }
        }
    }

    private void ShowLoadingScreen()
    {
        if (loadingScreen != null)
        {
            HideLoadingScreen();
        }

        GameObject popupGO;
        GameObject go = GameObject.Find("Canvas");
        if (go != null)
        {
            popupGO = Instantiate(popupPanLoad, go.transform);
            loadingScreen = popupGO.GetComponent<UILoadingPopup>();
        }
    }

    private void HideLoadingScreen()
    {
        if (loadingScreen == null)
            return;

        loadingScreen.Cancel();
        loadingScreen = null;
    }
}






/*
public enum MembershipPanelType
{
	NONE,
	App_Splash,
	App_Inside
}
*/

/*
[System.Serializable]
public class MembershipPanelPosition {
	public MembershipPanelType type;
	public Vector2 place;
}
*/
