using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class UIPanelSplash : MonoBehaviour
{

    [SerializeField] GameObject PopupPanelMobileGuestMemb = null;

    //	public GameObject background;
    public Transform popupsHolder;
    public Button buttonPlay;

    public string nextScene;


    // Use this for initialization
    void Start()
    {
        Analitics.TreckScreen("Splash Screen");


        if (string.IsNullOrEmpty(nextScene))
        {
            nextScene = "MapScreen";
        }

#if !UNITY_WEBGL
        buttonPlay.interactable = false;
        NetworkController.Instance.CheckNetwork(tryToLogin);

#else
			tryToLogin(true);
#endif
    }

    void OnEnable()
    {
        //	PlayerPrefs.DeleteAll ();
    }

    void Update()
    {

    }

    void OnDisable()
    {
        CancelInvoke();
    }


    bool _isNetwork;
    void tryToLogin(bool isNetwork)
    {
        _isNetwork = isNetwork;

        login();
        if (_isNetwork)
        {
        }
        else
        {
            allowPlayButton();
        }
    }

    void login()
    {
        if (UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId))
        {
            allowPlayButton();
#if UNITY_WEBGL && !UNITY_EDITOR
				LoginHelper.CheckLogin (onCheckLogin);
#endif
        }
        else
        {
            if (buttonPlay != null)
            {
                buttonPlay.interactable = false;
            }
            LoginHelper.CheckLogin(onCheckLogin);
        }
    }

    void onCheckLogin(LoginErrors error)
    {
#if !UNITY_WEBGL
        if (_isNetwork)
        {
            if (error == LoginErrors.None)
            {
                LoginHelper.Login(onLoginDone, SaveStatController.Instance.UserName, SaveStatController.Instance.UserPassword);
                //				LoginHelper.Login (null, SaveStatController.Instance.UserTO.userID);
            }
            else
            {
                SaveStatController.Instance.UserTO = null;
                UsersController.Instance.UserTO = null;
                UsersController.Instance.UserId = SaveStatController.GuestUserId;
                allowPlayButton();
            }
        }
#else
		allowPlayButton ();
#endif
    }

    void onLoginDone(LoginErrors err)
    {
        StartCoroutine(waitFroUserData());
    }

    IEnumerator waitFroUserData()
    {
        while (!UsersController.Instance.IsUserDataReady)
        {

            yield return new WaitForEndOfFrame();
            LogConntroller.Instance.Log("NotReady");
        }
        allowPlayButton();
        yield return null;
    }

    void allowPlayButton()
    {
        if (buttonPlay != null)
        {
            buttonPlay.interactable = true;
        }
    }

    void onUserDataLoaded()
    {
        UsersController.Instance.OnLoadData -= onUserDataLoaded;
        onLoginResponse(LoginErrors.None);
    }

    void onLoginResponse(LoginErrors result)
    {
        if (result == LoginErrors.None)
        {

        }
        else
        {

        }
        allowPlayButton();
    }

    public void OnPlayClick()
    {
        LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 10");/////////////////
        UAManager.SendCustomEvent(UACustomEventType.GameStart);///

#if UNITY_WEBGL
		LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 20");/////////////////
	
		
		if(!UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId) && !string.IsNullOrEmpty (UsersController.Instance.UserId)) {
			LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 30");/////////////////
			loadNextScene ();
		} else {
			LoginHelper.CheckLogin(onWebSecondLoginCheck);
			LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 40");/////////////////
//			showGuestShipPopup();
		}
#else
        LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 50");/////////////////
        if (string.IsNullOrEmpty(UsersController.Instance.UserId)
            || (UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId)
                 && !UsersController.Instance.IsPurchase))
        {
            LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 100");/////////////////
            showMemberShipPopup();
            LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 110");/////////////////

        }
        else
        {
            LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 120");/////////////////
            LogConntroller.Instance.Log("UserId:" + UsersController.Instance.UserId + " PurchaseTransactionId:" + PlayerPrefs.GetString("PurchaseTransactionID", string.Empty));
            LoggerUtils.LogMessage("[UIPanelSplash].OnPlayClick - 140");/////////////////
            loadNextScene();
        }
#endif
    }

    void onWebSecondLoginCheck(LoginErrors error)
    {
#if UNITY_WEBGL
		if (error == LoginErrors.None) {
			loadNextScene ();
		} else {
			showGuestShipPopup();
		}
#else
        showGuestShipPopup();
#endif
    }

    void loadNextScene()
    {
        LoggerUtils.LogMessage("[UIPanelSplash].loadNextScene - 10 " + nextScene);/////////////////   
        //LogConntroller.Instance.Log("loadNextScene: " + nextScene);
        //SceneManager.LoadScene(nextScene);        
        if (SceneController.Instance == null)
        {
            LoggerUtils.LogMessage("[UIPanelSplash].loadNextScene - 20 SceneController.Instance == null");///////////////// 
            SceneController.Instance = new SceneController();
        }

        SceneController.Instance.LoadScene(nextScene);
        LoggerUtils.LogMessage("[UIPanelSplash].loadNextScene - 30 ");/////////////////   

    }

    public void OpenLoginPopup()
    {
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanLogin") as GameObject, popupsHolder);

        UILoginPanel ulp = popup.GetComponent<UILoginPanel>();
        ulp.OnSuccess = loadNextScene;
    }

    void showMemberShipPopup()
    {
        LoggerUtils.LogMessage("[UIPanelSplash].showMemberShipPopup - 10");/////////////////


        // GameObject popup = Instantiate(PopupPanelMobileGuestMemb, popupsHolder);
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanMobGuestMemb") as GameObject, popupsHolder);
        LoggerUtils.LogMessage("[UIPanelSplash].showMemberShipPopup - 51");/////////////////

        UIPopupMembership upm = popup.GetComponent<UIPopupMembership>();
        LoggerUtils.LogMessage("[UIPanelSplash].showMemberShipPopup - 70");/////////////////

        upm.init();
        upm.onSucsess = loadNextScene;
        upm.onFail = loadNextScene;
        LoggerUtils.LogMessage("[UIPanelSplash].showMemberShipPopup - 100");/////////////////

    }

    void showGuestShipPopup()
    {
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanWebMemb") as GameObject, popupsHolder);

        UIPopupMembership upm = popup.GetComponent<UIPopupMembership>();
        upm.init();
        upm.onSucsess = loadNextScene;
        upm.onFail = loadNextScene;
    }
}
