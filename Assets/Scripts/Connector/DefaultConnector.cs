using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultConnector : IDataConnector
{

	public CETUserTO isLogin () {

		CETUserTO userTO = SaveStatController.Instance.UserTO;
		if (userTO != null) {
			DateTime lastLogin = SaveStatController.Instance.LastLogin;
			DateTime now = DateTime.Now;

			TimeSpan diff = now - lastLogin;

			if (GameAssets.Instance.DEBUG_ACTIVE) {
				if (diff.Days == 0 && diff.Minutes < 5) {
					UsersController.Instance.UserId = userTO.userID;
					return userTO;
				}
			} else {
				if (diff.Days < GameAssets.Instance.keepLoginSessionDays) {
					UsersController.Instance.UserId = userTO.userID;
					return userTO;
				}
			}
		}
		return null;
	}

	public void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userName, string userPassword) {
		new DefaultLogin (callBack, userName, userPassword);
	}


//	public void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userId) {
//		new DefaultLogin (callBack, userId);
//	}

	public void logout () {
		
	}

	public void isSubscription (EventHandlerError callBack, string callBackGameObject, string callBackFunction, CETUserTO userTO) {
		new DefaultIsSubscription (callBack, userTO);
	}

	public void setSchool (Action<CETUserTO> callBack, string callBackGameObject, string callBackFunction, CETUserTO userTO, string schoolId) {
		new DefaultSetSchool (callBack, userTO, schoolId);
	}

	public void getUser (EventHandlerBool callBack, string callBackGameObject, string callBackFunction) {
	}

	public void refreshSession() {
	}

	public void showForgetPasswordPopup() {
		string url = "https://ebag.cet.ac.il/";
		Application.OpenURL (url);
	}

	public void showLoginPopup(EventHandlerError callBack, string callBackGameObject, string callBackFunction) {
		
	}

}

public class DefaultLogin
{
	EventHandlerError _callBack;
	CETUserResponseTO  _userTO;
	string _userName;
	string _userPassword;
	string _userId;

	public DefaultLogin(EventHandlerError callBack, string userName, string userPassword)
	{
		_callBack = callBack;
		_userName = userName;
		_userPassword = userPassword;
		_userId = string.Empty;
		CETDataController.Instance.Login (onLoginResponse, userName, userPassword);
	}
/*
	public DefaultLogin(EventHandlerError callBack, string userId)
	{
		_callBack = callBack;
		_userName = string.Empty;
		_userPassword = string.Empty;
		_userId = userId;

		CETDataController.Instance.Login (onLoginResponse, userId);
	}
*/

	void onLoginResponse(ICETData response)
	{
        Debug.Log("On DefaultConnector.OnLoginResp - 10");
		if (_callBack != null) {
			if (response != null) {
                Debug.Log("On DefaultConnector.OnLoginResp - 20");
                CETUserResponseTO userTO = (CETUserResponseTO)response;
				_userTO = userTO;
				if (string.IsNullOrEmpty (_userTO.value.user.userID)) {
                    Debug.Log("On DefaultConnector.OnLoginResp - 30");
                    _callBack (LoginErrors.UserPassword);
				} else {
                    Debug.Log("On DefaultConnector.OnLoginResp - 60");
                    if (GameAssets.Instance.DEBUG_ACTIVE && GameAssets.Instance.DEBUG_SKIP_SUBSCRIPTION) {
                        Debug.Log("On DefaultConnector.OnLoginResp - 70");
                        UsersController.Instance.UserTO = _userTO.value.user;
						UsersController.Instance.UserId = _userTO.value.user.userID;

						_callBack (LoginErrors.None);
					} else {
                        Debug.Log("On DefaultConnector.OnLoginResp - 90");
                        if (_userTO.value.user.schools.Length > 1) {
                            Debug.Log("On DefaultConnector.OnLoginResp - 100");
                            if (string.IsNullOrEmpty (SaveStatController.Instance.SchoolId)) {
								SceneController.Instance.ShowLoginPopup (onSetSchoolResponse, _userTO.value.user);
							} else {
								UsersController.Instance.dataConnector.setSchool (onSetSchoolResponse, "", "", _userTO.value.user, SaveStatController.Instance.SchoolId);
							}
						} else {
                            Debug.Log("On DefaultConnector.OnLoginResp - 110");
                            UsersController.Instance.dataConnector.isSubscription (onSubscriptionResponse, "", "", _userTO.value.user);
						}
					}
					return;
				}
				_callBack (LoginErrors.UserPassword);
			} else { 
				_callBack (LoginErrors.System);
			}
		}
	}

	void onSubscriptionResponse(LoginErrors res)
	{
		LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 10 -" + res.ToString());
        if (res == LoginErrors.None) {
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 30 - No Errors");
            UsersController.Instance.OnLoadData += onUserDataLoaded;
			UsersController.Instance.UserTO = _userTO.value.user;
			UsersController.Instance.UserId = _userTO.value.user.userID;

			SaveStatController.Instance.UserName = _userName;
			SaveStatController.Instance.UserPassword = _userPassword;

			SaveStatController.Instance.UserTO = _userTO.value.user;
			SaveStatController.Instance.LastLogin = System.DateTime.Now;

			_callBack(LoginErrors.None);
		} else {
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 60 - Errors -> Logout");

            UsersController.Instance.logout ();

			_callBack(LoginErrors.Subscription);
		}
	}

	void onSetSchoolResponse(CETUserTO user)
	{
		UsersController.Instance.dataConnector.isSubscription (onSubscriptionResponse, "", "", user);
	}


	void onUserDataLoaded() {
		UsersController.Instance.OnLoadData -= onUserDataLoaded;
		_callBack(LoginErrors.None);
	}




}

public class DefaultIsSubscription
{
	EventHandlerError _callBack;
	CETUserTO _userTO;

	public DefaultIsSubscription(EventHandlerError callBack, CETUserTO userTO)
	{
		_callBack = callBack;
		_userTO = userTO;
		CETDataController.Instance.IsSubscription (onSubscriptionResponse, userTO.token);
	}

	void onSubscriptionResponse(ICETData response)
	{
        LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 10 - ");

        if (_callBack != null && response != null) {
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 20 - ");
            CETSubscriptionResponseTO subscriptionTO = (CETSubscriptionResponseTO)response;
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 30 - ");

            _callBack((subscriptionTO.ok) ? LoginErrors.None : LoginErrors.Subscription);
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 40 - ");

        }
        else {
            LoggerUtils.LogMessage("On DefaultConnector.onSubscriptionResponse - 110 - ");

        }
    }

}



public class DefaultSetSchool
{
	Action<CETUserTO> _callBack;
	CETUserTO _userTO;
	string _schoolId;
	public DefaultSetSchool(Action<CETUserTO> callBack, CETUserTO userTO, string schoolId)
	{
		_callBack = callBack;
		_userTO = userTO;
		_schoolId = schoolId;
		CETDataController.Instance.SetSchool (onSetSchoolResponse, userTO.token, _schoolId);
	}

	void onSetSchoolResponse(ICETData response)
	{
		if (_callBack != null) {
			CETSubscriptionResponseTO subscriptionTO = (CETSubscriptionResponseTO)response;
			SaveStatController.Instance.SchoolId = _schoolId;
			_callBack (_userTO);
		} else {

		}
	}

}
