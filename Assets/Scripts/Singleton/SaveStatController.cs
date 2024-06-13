using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveStatController : MonoBehaviour {
	public static SaveStatController Instance = null;
	public static string GuestUserId = "guest";

	public ISaveState connector;

	void Awake()
	{
		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad (gameObject);
			SingletonLoader.CheckSingleton();
		} else if (Instance != this) {
			Destroy (gameObject);
		} 
	}


/*
	void Start () { }
	void OnEnable() { }
	void Update () { }
*/


	public void init() {
		bool m = MusicState;
		bool s = SoundState;
		bool s3 = S3FirstTimeInit;

		isInited = true;

		#if UNITY_WEBGL && !UNITY_EDITOR
		connector = gameObject.AddComponent<WebGLSaveState> ();
		#else
		connector = gameObject.AddComponent<DefaultSaveState> ();
		#endif

		connector.init ();
		if (!s3) {
			Invoke("loadJunkFile", 0.5f);
		}
	}

	void loadJunkFile()
	{
		connector.getUserData (onJunkFileLoaded, "", "", "conf.xml");
	}

	void onJunkFileLoaded(string content)
	{
		S3FirstTimeInit = true;
		LogConntroller.Instance.Log ("onJunkFileLoaded");
	}

	public void StartLoad(string userId)
	{
		StartCoroutine (Load (userId));
	}

	public void StartSave(UserDataTO userData)
	{
		StartCoroutine (Save (userData));
	}

	IEnumerator Load(string userId)
	{
		LoggerUtils.LogMessage("[SaveStatController].Load - 10 - ");//////////


		LogConntroller.Instance.Log ("SaveStatController.Load - user id = " + userId);
		string LoginUrl = GameAssets.URL_LoadState;
		string file = "ID_" + userId;

//		LoginUrl += string.Format("?fileName={0}", file);
//		WWW www = new WWW(LoginUrl);

		WWWForm form = new WWWForm();
		form.AddField("fileName", file);

		WWW www = new WWW(LoginUrl, form);

		yield return www;

		Debug.Log("SaveStatController.Load");
		createUserData (userId, www);
	}

	IEnumerator Save(UserDataTO userData)
	{
		string LoginUrl = GameAssets.URL_SaveState;
		string file = "ID_" + userData.UserId;
		string json = userData.toJson ();

//		LoginUrl += string.Format("?fileName={0}&file={1}", file, json);
//		WWW www = new WWW(LoginUrl);

		WWWForm form = new WWWForm ();
		form.AddField ("fileName", file);
		form.AddField ("file", json);

		WWW www = new WWW(LoginUrl, form);

		yield return www;

		bool b = false;
		bool.TryParse (www.text, out b);

		if (!b) {
			yield return new WaitForSeconds (2f);
			userData.MarkToSave();
		}
		LogConntroller.Instance.Log("SaveStatController.Save - '" + www.text + "' - '" + www.error + "'");
	}

	void createUserData(string userId, WWW www)
	{
		try {

			if(www.error != null)
			{
				Debug.Log ("SaveStatController.createUserData - Fail\n" + www.error );
			}
			else 
			{
				string json = www.text;

				UserDataTO userData = UserDataTO.create(json, userId);
				if(UsersController.Instance.userData == null || UsersController.Instance.userData.UserId.Equals(userData.UserId)) {
					if(UsersController.Instance.userData.Merge(userData)) {
						UsersController.Instance.save(UsersController.Instance.userData);
					}

					LogConntroller.Instance.Log("SaveStatController.createUserData - Done");
				}
			}
		} catch (System.Exception e) {
			LogConntroller.Instance.Log("SaveStatController.createUserData - Fail\n" + e.Message + "\n" + e.StackTrace + "\n" + www.text);
		}
		if (UsersController.Instance.OnLoadData != null) {
			UsersController.Instance.OnLoadData ();
		}

	}




	#region Local State


	string LocalStateKey(string userId)
	{
        string lsk = Keys.LocalState.ToString() + "_" + userId;

        return lsk;
	}

	public void StartSaveLocal(UserDataTO userData)
	{
		string json = userData.toJson ();
		Debug.Log ("Save Data: \n" + json);
		PlayerPrefs.SetString (LocalStateKey(userData.UserId), json);
	}

	public UserDataTO StartLoadLocal(string userId)
	{
		return UserDataTO.create(PlayerPrefs.GetString (LocalStateKey(userId) , "{}"), userId);
	}
	#endregion

	#region basic state
	bool isInited = false;
	bool musicState;
	bool soundState;
	bool _S3FirstTimeInit;

	public bool MusicState
	{
		get {
			if (!isInited) {
				musicState = (PlayerPrefs.GetInt (Keys.MusicEnable.ToString (), 1) == 1);
			}
			return musicState;
		}
		set {
			musicState = value;
			PlayerPrefs.SetInt (Keys.MusicEnable.ToString(), value ? 1 : 0);
		}
	}

	public bool SoundState
	{
		get {
			if (!isInited) {
				soundState = (PlayerPrefs.GetInt (Keys.SoundEnable.ToString (), 1) == 1);
			}
			return soundState;
		}
		set {
			soundState = value;
			PlayerPrefs.SetInt (Keys.SoundEnable.ToString(), value ? 1 : 0);
		}
	}

	public bool S3FirstTimeInit
	{
		get {
			if (!isInited) {
				_S3FirstTimeInit = (PlayerPrefs.GetInt (Keys.S3FirstTimeInit.ToString (), 0) == 1);
			}
			return _S3FirstTimeInit;
		}
		set {
			_S3FirstTimeInit = value;
			PlayerPrefs.SetInt (Keys.S3FirstTimeInit.ToString(), value ? 1 : 0);
		}
	}


	public string UserName
	{
		get {
			return PlayerPrefs.GetString (Keys.UserName.ToString (), "");
		}
		set {
			PlayerPrefs.SetString(Keys.UserName.ToString(), value);
		}
	}

	public string UserPassword
	{
		get {
			return PlayerPrefs.GetString (Keys.UserPassword.ToString (), "");
		}
		set { 
			PlayerPrefs.SetString(Keys.UserPassword.ToString(), value);
		}
	}

	public string SchoolId
	{
		get {
			return PlayerPrefs.GetString (Keys.SchoolId.ToString (), "");
		}
		set { 
			PlayerPrefs.SetString(Keys.SchoolId.ToString(), value);
		}
	}



	public CETUserTO UserTO
	{
		get {
			string json = PlayerPrefs.GetString (Keys.UserTO.ToString (), "{}");

			CETUserTO data = new CETUserTO ();
			JsonUtility.FromJsonOverwrite (json, data);

			return !string.IsNullOrEmpty(data.userID) ? data : null;
		}
		set { 
			PlayerPrefs.SetString(
				Keys.UserTO.ToString(),
				(value != null) ? JsonUtility.ToJson(value) : "{}"
			);
		}
	}

	public DateTime LastLogin
	{
		get {
			return new DateTime(long.Parse(PlayerPrefs.GetString (Keys.LastLogin.ToString (), "0")));
		}
		set { 
			PlayerPrefs.SetString(Keys.LastLogin.ToString(), value.Ticks.ToString());
		}
	}



	public string LastUserId
	{
		get {
			return PlayerPrefs.GetString (Keys.LastUserId.ToString (), "guest");
		}
		set { 
			PlayerPrefs.SetString(Keys.LastUserId.ToString(), value);
		}
	}




	public List<string> xAPIEvents
	{
		get {
			string json = PlayerPrefs.GetString (Keys.xAPIEvents.ToString (), "{}");
			return JsonUtility.FromJson<List<string>> (json);
		}
		set { 
			PlayerPrefs.SetString(
				Keys.xAPIEvents.ToString(),
				(value != null) ? JsonUtility.ToJson(value) : "{}"
			);
		}
	}



	#endregion



}

public enum Keys
{
	LocalState,
	UserName,
	UserPassword,
	SchoolId,
	UserTO,
	MusicEnable,
	SoundEnable,
	LastLogin,
	LastUserId,
	xAPIEvents,
	S3FirstTimeInit,
}

