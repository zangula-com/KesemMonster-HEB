using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UsersController : MonoBehaviour
{
    public delegate void onLoadDataDelegate();
    public onLoadDataDelegate OnLoadData;

    public static UsersController Instance = null;

    public IDataConnector dataConnector;
    public UserDataTO userData;
    private bool isUserDataReady = false;
    public bool IsUserDataReady
    {
        get
        {
            return isUserDataReady;
        }
        set
        {
            isUserDataReady = value;
            LoggerUtils.LogMessage("IsUserDataReady = " + (value ? "true" : "false"));/////


        }
    }

    public CETUserTO UserTO;
    public bool isIDMLogin;

    float passedTimeSave = 0;
    float passedTimeRefresh = 0;

    Dictionary<string, UserDataTO> dataToSave = new Dictionary<string, UserDataTO>();

    public string UserId
    {
        set
        {

            if (userData == null || userData.UserId != value)
            {
                UserDataTO GuestUserData = null;
                if (userData != null)
                {
                    if (userData.UserId.Equals(SaveStatController.GuestUserId))
                    {
                        GuestUserData = userData;
                    }
                    else
                    {
                        save(userData);
                    }
                }
                loadData(value, GuestUserData);

#if !UNITY_WEBGL
                SaveStatController.Instance.LastUserId = value;
#endif

                //				if (oldUserData != null) {
                //					copyDataFromGuest (oldUserData);
                //				}
            }
        }
        get
        {
            return (userData != null) ? userData.UserId : SaveStatController.GuestUserId;
        }
    }



    public bool IsPurchase
    {
        get
        {

            return (!string.IsNullOrEmpty(PurchaseTransactionID));
        }
    }


    string mPurchaseTransactionID = null;


    public string PurchaseTransactionID
    {

        set
        {
            mPurchaseTransactionID = value;
            PlayerPrefs.SetString("PurchaseTransactionID", value);
        }
        get
        {

            if (mPurchaseTransactionID == null)
            {
                mPurchaseTransactionID = PlayerPrefs.GetString("PurchaseTransactionID", string.Empty);
            }
            return mPurchaseTransactionID;
        }
    }


    // Use this for initialization
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SingletonLoader.CheckSingleton();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {

        if (GameAssets.Instance == null)
        {
            LoggerUtils.LogError("GameAssets Instance not ready");///
            //return;
        }
        else
        {
            if (GameAssets.Instance.TimerSeconds_Save > 0f)
            {
                passedTimeSave += Time.deltaTime;
                if (passedTimeSave >= GameAssets.Instance.TimerSeconds_Save)
                {
                    passedTimeSave = 0;
                    if (NetworkController.Instance.IsNetwork)
                    {
                        SaveAllData();
                    }
                }
            }

            if (GameAssets.Instance.TimerSeconds_Refresh > 0f && !string.IsNullOrEmpty(UserId) && !UserId.Equals(SaveStatController.GuestUserId))
            {
                passedTimeRefresh += Time.deltaTime;
                if (passedTimeRefresh >= GameAssets.Instance.TimerSeconds_Refresh)
                {
                    passedTimeRefresh = 0;
                    if (dataConnector != null)
                    {
                        dataConnector.refreshSession();
                    }
                }
            }
        }
    }

    public void init()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
			dataConnector = new WebGLConnector();
//			UserId = dataConnector.getUserId ();
			UserId = SaveStatController.Instance.LastUserId;
#else
        dataConnector = new DefaultConnector();

        UserTO = SaveStatController.Instance.UserTO;
        if (UserTO != null && !string.IsNullOrEmpty(UserTO.userID))
        {
            UserId = UserTO.userID;
        }
        else
        {
            UserId = SaveStatController.GuestUserId;
        }
#endif
    }


    void copyDataFromGuest(UserDataTO oldUserData)
    {
        if (
            (
                oldUserData.UserId.Equals(SaveStatController.GuestUserId) || string.IsNullOrEmpty(oldUserData.UserId)
            )
            &&
            (
                !string.IsNullOrEmpty(userData.UserId)
                &&
                !userData.UserId.Equals(SaveStatController.GuestUserId)
            )
        )
        {
            //			if (userData.Levels.Length == 0 && userData.Monsters.Length == 0) {
            oldUserData.UserId = userData.UserId;
            if (userData.Merge(oldUserData))
            {
                save(userData);
            }
            save(UserDataTO.create("{}", SaveStatController.GuestUserId), true);
            //			}
        }
    }

    public void clearUserData()
    {
        userData = UserDataTO.create("{}", userData.UserId);
        this.PurchaseTransactionID = string.Empty;
        save(userData, true);
    }

    void loadData(string userId, UserDataTO guestUserData)
    {

        userData = SaveStatController.Instance.StartLoadLocal(userId);

        if (!userId.Equals(SaveStatController.GuestUserId) && !string.IsNullOrEmpty(userId))
        {
            IsUserDataReady = false;
            //			SaveStatController.Instance.StartLoad (userId);
            SaveStateHelper.load(onServerLoad, userId, guestUserData);
        }
        else
        {
            IsUserDataReady = true;
        }

    }

    void saveData(UserDataTO userData)
    {
        SaveStatController.Instance.StartSaveLocal(userData);
        if (!userData.UserId.Equals(SaveStatController.GuestUserId) && !string.IsNullOrEmpty(userData.UserId))
        {
            //			SaveStatController.Instance.StartSave (userData);
            SaveStateHelper.save(onServerSave, userData);
        }
    }

    void onServerLoad(UserDataTO userData, UserDataTO guestUserData)
    {
        Debug.Log("onServerLoad" + userData.UserId);
        IsUserDataReady = true;
        if (UsersController.Instance.userData != null)
        {
            if (guestUserData != null && !UsersController.Instance.IsPurchase && UsersController.Instance.userData.Merge(guestUserData))
            {
                UsersController.Instance.save(UsersController.Instance.userData);

                UsersController.Instance.save(UserDataTO.create("{}", SaveStatController.GuestUserId));

                LogConntroller.Instance.Log("Merge User from Guest - Done");
            }

            if (UsersController.Instance.userData.UserId.Equals(userData.UserId))
            {
                if (UsersController.Instance.userData.Merge(userData))
                {
                    UsersController.Instance.save(UsersController.Instance.userData);
                }
                LogConntroller.Instance.Log("Merge User from Server - Done");
            }
        }
        if (UsersController.Instance.OnLoadData != null)
        {
            UsersController.Instance.OnLoadData();
        }
    }

    void onServerSave(UserDataTO userData, bool status)
    {
        Debug.Log("onServerSave" + status.ToString());
        if (!status)
        {
            userData.MarkToSave();
        }
    }

    public void SaveAllData()
    {


        Dictionary<string, UserDataTO> data = dataToSave;
        dataToSave = new Dictionary<string, UserDataTO>();

        foreach (UserDataTO ud in data.Values)
        {
            saveData(ud);
        }
        //		dataToSave.Clear ();
    }

    public void save(UserDataTO userDataToSave, bool replace = false)
    {

        string userId = (string.IsNullOrEmpty(userDataToSave.UserId)) ? SaveStatController.GuestUserId : userDataToSave.UserId;

        if (userDataToSave != null)
        {
            if (!dataToSave.ContainsKey(userId))
            {
                dataToSave.Add(userId, userDataToSave);
            }
            else if (replace)
            {
                dataToSave[userId] = userDataToSave;
            }
        }
    }


    public void logoutWithDelay(float delay)
    {
        Invoke("logout", delay);
    }



    public void logout()
    {
        UsersController.Instance.UserTO = null;
        UsersController.Instance.UserId = SaveStatController.GuestUserId;

        SaveStatController.Instance.UserTO = null;
        SaveStatController.Instance.UserPassword = string.Empty;
        SaveStatController.Instance.SchoolId = string.Empty;
        SaveStatController.Instance.LastLogin = DateTime.MinValue;

        if (isIDMLogin)
        {
            //         GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanWebMemb") as GameObject, popupsHolder);
            IDMLoginHelper.Logout();
        }
        this.dataConnector.logout();
    }
    private void OnDestroy()
    {
        Debug.Log("User Controller Destroy");
    }

}
