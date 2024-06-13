using System;
using System.Runtime.InteropServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WebGLConnector : IDataConnector {

	#if UNITY_WEBGL
	[DllImport("__Internal")]
	public static extern string IsLogin();

	[DllImport("__Internal")]
	public static extern string DoLogin(string callBackGameObject, string callBackFunction, string userName, string userPassword);

	[DllImport("__Internal")]
	public static extern string DoLogout();

	[DllImport("__Internal")]
	public static extern void GetUser(string callBackGameObject, string callBackFunction);

	[DllImport("__Internal")]
	public static extern void RefreshSession();

	[DllImport("__Internal")]
	public static extern void ShowForgetPasswordPopup();

	[DllImport("__Internal")]
	public static extern void ShowLoginPopup(string callBackGameObject, string callBackFunction);

	[DllImport("__Internal")]
	public static extern void IsSubscription(string callBackGameObject, string callBackFunction);

	[DllImport("__Internal")]
	public static extern string GetUserId();
	#endif

	string Key(string userId)
	{
		return "UserData_" + userId;
	}

	public CETUserTO isLogin () {
		#if UNITY_WEBGL
		LogConntroller.Instance.Log ("isLogin - 1");
		string json = IsLogin ();

		LogConntroller.Instance.Log ("isLogin - 2 : " + json);

		CETUserTO data = new CETUserTO ();
		JsonUtility.FromJsonOverwrite (json, data);

		if(!string.IsNullOrEmpty(data.userID) && !string.IsNullOrEmpty(data.token)) {
			return data;
		} else {
			return null;
		}
		#else
		return null;
		#endif
	}

	public void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userName, string userPassword) {
		#if UNITY_WEBGL
		WebGLConnector.DoLogin (callBackGameObject, callBackFunction, userName, userPassword);
		#endif
	}
/*
	public void login (EventHandlerError callBack, string callBackGameObject, string callBackFunction, string userId) {
		#if UNITY_WEBGL

		#endif
	}
*/
	public void logout () {
		#if UNITY_WEBGL
		WebGLConnector.DoLogout ();
		#endif
	}


	public void isSubscription (EventHandlerError callBack, string callBackGameObject, string callBackFunction, CETUserTO UserTO) {
		#if UNITY_WEBGL
		WebGLConnector.IsSubscription(callBackGameObject, callBackFunction);
		#endif
	}


	public void setSchool (Action<CETUserTO> callBack, string callBackGameObject, string callBackFunction, CETUserTO userTO, string schoolId) {

	}


	public void getUser (EventHandlerBool callBack, string callBackGameObject, string callBackFunction) {
		#if UNITY_WEBGL
		WebGLConnector.GetUser (callBackGameObject, callBackFunction);
		#endif
	}

	public void refreshSession() {
		#if UNITY_WEBGL
		WebGLConnector.RefreshSession ();
		#endif
	}

	public void showForgetPasswordPopup() {
		#if UNITY_WEBGL
		WebGLConnector.ShowForgetPasswordPopup ();
			#if UNITY_WEBGL && !UNITY_EDITOR
				WebGLInput.captureAllKeyboardInput = false;	
			#endif
		#endif
	}

	public void showLoginPopup(EventHandlerError callBack, string callBackGameObject, string callBackFunction) {
		#if UNITY_WEBGL
		WebGLConnector.ShowLoginPopup (callBackGameObject, callBackFunction);
			#if !UNITY_EDITOR
				WebGLInput.captureAllKeyboardInput = false;	
			#endif
		#endif
	}


}

/*
public class WebGLLogin
{
	public WebGLLogin(string callBackGameObject, string callBackFunction, string userName, string userPassword)
	{
		WebGLConnector.DoLogin (callBackGameObject, callBackFunction, userName, userPassword);

		if (l) {
			string json = WebGLConnector.GetUser ();

			Debug.Log ("json : " + json);

			if (string.IsNullOrEmpty (json)) {
				CETUserResponseTO data = new CETUserResponseTO ();
				JsonUtility.FromJsonOverwrite(json, data);

				UsersController.Instance.UserTO = data;
				UsersController.Instance.UserId = data.value.user.userID;
			}
		}
	}

	void onLoginResponse(ICETData response)
	{

		if(_callBack != null) {
			if (response != null) {
				if (response.GetType () == typeof(CETUserResponseTO)) {
					CETUserResponseTO authorizationTO = (CETUserResponseTO)response;

					if (string.IsNullOrEmpty (authorizationTO.value.user.userID)) {
						_callBack(false);
					} else {
						UsersController.Instance.UserTO = authorizationTO;
						UsersController.Instance.UserId = authorizationTO.value.user.userID;
						_callBack(true);
					}
				}
			}
		}
	}
}
*/