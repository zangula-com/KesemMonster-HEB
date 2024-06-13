using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SaveStateHelper : MonoBehaviour {

	UserDataTO _userData;
	string _userId;
	UserDataTO _guestUserData;
	int _numLoadTrys = 0;


	Action<UserDataTO, bool> _saveCallBack;
	Action<UserDataTO, UserDataTO> _loadCallBack;
/*
	void Start () { }
	void Update () { }
*/


	string fileName(UserDataTO userData)
	{
		return fileName (userData.UserId);
	}
	string fileName(string userId)
	{
		LoggerUtils.LogMessage("[SingletonLoader].fileName - 10");//////////


		string fileNameToSave = GameAssets.Instance.AppEnvironment.ToString() + "/" + GameAssets.Instance.AppId + "_" + userId;
		LoggerUtils.LogMessage("[SingletonLoader].fileName - 70 - "+fileNameToSave );//////////("fileNameToSave: "+ fileNameToSave);////////

		return fileNameToSave;
//		return Uri.EscapeUriString(GameAssets.Instance.AppEnvironment.ToString () + "//" + GameAssets.Instance.AppId + "_" + userId);
//		return GameAssets.Instance.AppId + "_" + GameAssets.Instance.AppEnvironment.ToString () + "_" + userId;
	}



	#region save
	public void Save(Action<UserDataTO, bool> callBack, UserDataTO userData)
	{
		_saveCallBack = callBack;
		_userData = userData;

		SaveStatController.Instance.connector.setUserData(onSaveDone, gameObject.name, "onWebSaveDone", fileName(_userData), _userData.toJson());
	}

	void onSaveDone(bool status)
	{
		Invoke ("destroy", 5f);
		_saveCallBack (_userData, status);
	}

	void onWebSaveDone(string json)
	{
		if (string.IsNullOrEmpty (json)) {
			onSaveDone (false);
		} else {
			CETUserResponseTO  userTO = new CETUserResponseTO();
			JsonUtility.FromJsonOverwrite(json, userTO);	
			if (userTO.ok) {
				onSaveDone (true);
			} else {
				onSaveDone (false);
			}
		}

	}
	#endregion

	#region load
	public void Load(Action<UserDataTO, UserDataTO> callBack, string userId, UserDataTO guestUserData) {
        LoggerUtils.LogMessage("[SaveStateHelper].load - 10");//////////
       
		_loadCallBack = callBack;
		_userId = userId;
		_guestUserData = guestUserData;

		SaveStatController.Instance.connector.getUserData(onLoadDone, gameObject.name, "onWebLoadDone", fileName(userId));

		_numLoadTrys++;
	}

	void onLoadDone(string json)
	{
		UserDataTO userTO = new UserDataTO();

		try { 
			JsonUtility.FromJsonOverwrite(json, userTO);	
		} catch {
			LogConntroller.Instance.Log ("Load User Data from Server Fail - try number: " + _numLoadTrys.ToString());
			if (_numLoadTrys <= GameAssets.Instance.s3_RetryLoadData) {
				
				load (_loadCallBack, _userId, _guestUserData);
				return;
			}
		}

		if (userTO != null) {
			userTO.OrganizeLevel ();
			userTO.OrganizeMonsters ();
		}

		Invoke ("destroy", 5f);
		if (_loadCallBack != null) {
			_loadCallBack (userTO, _guestUserData);
		}
	}
	void onWebLoadDone(string json)
	{
		onLoadDone (json);
	}

	#endregion

	void destroy()
	{
		Destroy (gameObject);
	}

	#region static

	public static void load(Action<UserDataTO, UserDataTO> callBack, string userId, UserDataTO guestUserData) {
		GameObject go = new GameObject ("LoadStateHelper" + System.DateTime.Now.Ticks);
		SaveStateHelper ssh = go.AddComponent<SaveStateHelper> ();
		ssh.Load (callBack, userId, guestUserData);
	}

	public static void save(Action<UserDataTO,bool> callBack, UserDataTO userData) {
		GameObject go = new GameObject ("SaveStateHelper" + System.DateTime.Now.Ticks);
		SaveStateHelper ssh = go.AddComponent<SaveStateHelper> ();
		ssh.Save (callBack, userData);
	}
	#endregion
}
