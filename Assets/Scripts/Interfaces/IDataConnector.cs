using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public delegate void EventHandlerBool(bool b);
public delegate void EventHandlerString(string s);
public delegate void EventHandlerError(LoginErrors error);

public interface IDataConnector {
	CETUserTO isLogin ();
	void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userName, string userPassword);
//	void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userId);
	void logout ();
	void isSubscription (EventHandlerError callBack, string callBackGameObject, string callBackFunction, CETUserTO UserTO);
	void setSchool (Action<CETUserTO> callBack, string callBackGameObject, string callBackFunction, CETUserTO UserTO, string schoolId);
	void getUser (EventHandlerBool callBack, string callBackGameObject, string callBackFunction);
	void refreshSession ();
	void showForgetPasswordPopup ();
	void showLoginPopup (EventHandlerError callBack, string callBackGameObject, string callBackFunction);




}
