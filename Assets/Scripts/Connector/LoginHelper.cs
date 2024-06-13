using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoginHelper : MonoBehaviour
{

    EventHandlerError _callBack;
    string _userName;
    string _userPassword;
    string _userId;
    CETUserTO _userTO;

    /*
        void Start () { }
        void Update () { }
    */


    public void checkLogin(EventHandlerError callBack)
    {
        _callBack = callBack;
        CETUserTO user = UsersController.Instance.dataConnector.isLogin();

        if (user != null)
        {
            LogConntroller.Instance.Log("CheckLogin: " + "OK");
            _userTO = user;
#if UNITY_WEBGL && !UNITY_EDITOR
				UsersController.Instance.dataConnector.isSubscription (onSubscriptionResponse, gameObject.name, "onWebSubscriptionResponse", _userTO);
#else
            onLoginResponse(LoginErrors.None);
#endif
        }
        else
        {
            LogConntroller.Instance.Log("CheckLogin: " + "null");
            onLoginResponse(LoginErrors.UserPassword);
        }
    }

    public void login(EventHandlerError callBack, string userName, string userPassword)
    {
        _callBack = callBack;
        _userName = userName;
        _userPassword = userPassword;
        _userId = string.Empty;


        UsersController.Instance.dataConnector.login(
            onLoginResponse,
            gameObject.name,
            "onWebLoginResponse",
            userName,
            userPassword
        );
    }

    public void webLogin(EventHandlerError callBack)
    {
        _callBack = callBack;
        _userName = string.Empty;
        _userPassword = string.Empty;
        _userId = string.Empty;

        UsersController.Instance.dataConnector.showLoginPopup(
            onLoginResponse,
            gameObject.name,
            "onWebLoginResponse"
        );
    }

    void onLoginResponse(LoginErrors result)
    {
        LogConntroller.Instance.Log("onLoginResponse");
        if (_callBack != null)
        {
            _callBack(result);
        }
        Invoke("destroy", 5f);
    }

    void onWebLoginResponse(string json)
    {
        LogConntroller.Instance.Log("onWebUserResponse: " + json);

        if (string.IsNullOrEmpty(json))
        {
            onLoginResponse(LoginErrors.UserPassword);
        }
        else
        {
            CETUserTO data = new CETUserTO();

            JsonUtility.FromJsonOverwrite(json, data);

            if (data != null && !string.IsNullOrEmpty(data.userID))
            {
                _userTO = data;
                if (GameAssets.Instance.DEBUG_ACTIVE && GameAssets.Instance.DEBUG_SKIP_SUBSCRIPTION)
                {
                    onSubscriptionResponse(LoginErrors.None);
                }
                else
                {
                    UsersController.Instance.dataConnector.isSubscription(onSubscriptionResponse, gameObject.name, "onWebSubscriptionResponse", _userTO);
                }
            }
            else
            {
                onLoginResponse(LoginErrors.UserPassword);
            }
        }
    }


    void onWebSubscriptionResponse(string json)
    {
        LogConntroller.Instance.Log("onWebSubscriptionResponse: " + json);

        if (string.IsNullOrEmpty(json))
        {
            UsersController.Instance.logout();

            onSubscriptionResponse(LoginErrors.Subscription);
        }
        else
        {
            CETUserResponseTO userTO = new CETUserResponseTO();
            JsonUtility.FromJsonOverwrite(json, userTO);
            if (userTO.ok)
            {
                onSubscriptionResponse(LoginErrors.None);
            }
            else
            {
                onSubscriptionResponse(LoginErrors.Subscription);
            }
        }
    }


    void onSubscriptionResponse(LoginErrors res)
    {
        LogConntroller.Instance.Log("onSubscriptionResponse: " + res.ToString());
        if (res == LoginErrors.None)
        {
            UsersController.Instance.OnLoadData += onUserDataLoaded;
            UsersController.Instance.UserTO = _userTO;
            UsersController.Instance.UserId = _userTO.userID;

#if !UNITY_WEBGL
            SaveStatController.Instance.UserName = _userName;
            SaveStatController.Instance.UserPassword = _userPassword;
            SaveStatController.Instance.UserTO = _userTO;
            SaveStatController.Instance.LastLogin = System.DateTime.Now;
#endif

        }
        else
        {
            onLoginResponse(LoginErrors.Subscription);
            //			UsersController.Instance.logoutWithDelay (0.3f);
        }
    }

    void onUserDataLoaded()
    {
        LogConntroller.Instance.Log("onUserDataLoaded");
        UsersController.Instance.OnLoadData -= onUserDataLoaded;
        onLoginResponse(LoginErrors.None);
    }


    void destroy()
    {
        Destroy(gameObject);
    }

    #region static
    /*
        public static void Login(EventHandlerError callBack, string userId) {
            GameObject LoginHelperGO = new GameObject("LoginHelper_" + System.DateTime.Now.Ticks);
            LoginHelper ca = LoginHelperGO.AddComponent<LoginHelper> ();
            ca.login (callBack, userId);
        }
    */


    public static void Login(EventHandlerError callBack, string userName, string password)
    {
        LoggerUtils.LogMessage("[LoginHelper].Login - 10 ");////////////////
        GameObject LoginHelperGO = new GameObject("LoginHelper_" + System.DateTime.Now.Ticks);
        LoggerUtils.LogMessage("[LoginHelper].Login - 20 ");////////////////
        LoginHelper ca = LoginHelperGO.AddComponent<LoginHelper>();
        LoggerUtils.LogMessage("[LoginHelper].Login - 30 ");////////////////
        ca.login(callBack, userName, password);
        LoggerUtils.LogMessage("[LoginHelper].Login - 40 ");////////////////
    }

    public static void CheckLogin(EventHandlerError callBack)
    {
        LogConntroller.Instance.Log("CheckLogin - 1");
        GameObject LoginHelperGO = new GameObject("LoginHelper_" + System.DateTime.Now.Ticks);
        LoginHelper ca = LoginHelperGO.AddComponent<LoginHelper>();
        ca.checkLogin(callBack);
    }


    public static void WebLogin(EventHandlerError callBack)
    {
        LogConntroller.Instance.Log("WebLogin - 2");
        GameObject LoginHelperGO = new GameObject("LoginHelper_" + System.DateTime.Now.Ticks);
        LoginHelper ca = LoginHelperGO.AddComponent<LoginHelper>();
        ca.webLogin(callBack);
    }


    #endregion
}
