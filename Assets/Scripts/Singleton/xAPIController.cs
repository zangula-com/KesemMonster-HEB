using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SimpleJSON;

public class xAPIController : MonoBehaviour {
	public static xAPIController Instance;

	public static float submitEverySeconds = 10f;


	public xAPIConfigurations configurations;


	List<string> eventsQueue = new List<string> ();
	float passedTime = 0f;

	bool isLaunched;


	void Awake () {
		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad (gameObject);
			SingletonLoader.CheckSingleton();
		} else if (Instance != this) {
			Destroy (gameObject);
		}
	}

	void OnApplicationQuit()
	{
		addExitEvent ();
		SubmitAllEvents ();
		Debug.Log("Application ending after " + Time.time + " seconds");
	}

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if (!GameAssets.Instance.xApi_active) {
			return;
		}
		passedTime += Time.deltaTime;

		if (passedTime >= xAPIController.submitEverySeconds) {
			if (NetworkController.Instance.IsNetwork) {
				passedTime = 0;
				SubmitAllEvents ();
			}
		}
	}

	public void init()
	{
		eventsQueue = SaveStatController.Instance.xAPIEvents;

		loadXML ();
	}


	public void loadXML()
	{
		StartCoroutine (XMLTool.LoadxAPIXML ());
	}

	void SubmitAllEvents() {
		if (!GameAssets.Instance.xApi_active) {
			return;
		}
		if (eventsQueue.Count > 0) {
			string[] data = eventsQueue.ToArray ();
			eventsQueue.Clear ();

			SubmitEvents (data);
		}
	}

	void SubmitEvents(string[] events)
	{
		if (!GameAssets.Instance.xApi_active) {
			return;
		}

		JSONObject jo = new JSONObject(); 
		jo["ClientTimeStamp"] = xAPIEventHelper.getTimestamp();

		JSONArray ja = new JSONArray ();
		foreach (string json in events) {
			ja.Add (json);
		}
		jo["Events"] = ja;

		Debug.Log ("json:'" + jo.ToString() + "'");

		StartCoroutine (Submit (jo.ToString(), events));
	}


	IEnumerator Submit(string jsonData, string[] events)
	{
		string url = GameAssets.URL_xAPI;

		Dictionary<string, string> headers = new Dictionary<string, string> (); 

		headers.Add("Accept", "application/json");
		headers.Add("Accept-Encoding", "gzip, deflate");
		headers.Add("Accept-Language", "en-US,en;q=0.8");
		headers.Add("Content-Type", "application/json");
//		headers.Add("Referer", "http://lo.testing.cet.ac.il/player/?task=" + GameAssets.Instance.xApi_documentId +"&sitekey=ebag");

		byte[] data=System.Text.Encoding.UTF8.GetBytes(jsonData);

		WWW www=new WWW(url, data, headers);

		yield return www;

		if (!string.IsNullOrEmpty (www.error)) {

//			yield return new WaitForSeconds (2f);
//			eventsQueue.AddRange (new List<string> (events));
			LogConntroller.Instance.Log ("Error to send xApi:" + www.error);
		} else {
//			bool b = false;
//			bool.TryParse (www.text, out b);
//			if (!b) {
//				yield return new WaitForSeconds (2f);
//				eventsQueue.AddRange (new List<string> (events));
//			}
		}
		LogConntroller.Instance.Log("xApi send event - '" + www.text + "' - '" + www.error + "'");
	}

	void addEventsToQueue(string json) {
		eventsQueue.Add (json);
		SaveStatController.Instance.xAPIEvents = eventsQueue;
	}

	public void addEnterEvent() {
		try {
			JSONObject evt = null;
			if (!isLaunched && UsersController.Instance.UserTO != null) {
				evt = xAPIEventHelper.createEnterToQuestionnaire ();
				if (evt != null) {
					addEventsToQueue (evt.ToString());
					isLaunched = true;
				}
			}
		} catch (Exception e) { 
			LogConntroller.Instance.Log("addEnterEvent" + e.Message);
		}
	}

	public void addExitEvent() {
		try {
			JSONObject evt = null;
			if (UsersController.Instance.UserTO != null) {
				evt = xAPIEventHelper.createExitFromQuestionnaire (0);
				if (evt != null) {
					addEventsToQueue (evt.ToString());
					isLaunched = false;
				}
			}
		} catch (Exception e) { }
	}

	public void addEnterPageEvent(int levelId, string pageId) {
		try {
			JSONObject evt = null;
			if (UsersController.Instance.UserTO != null) {
				evt = xAPIEventHelper.createEnterPage (
					levelId
					, pageId
				);

				if (evt != null) {
					addEventsToQueue (evt.ToString());
				}
			}
		} catch (Exception e) { }
	}

	public void addExitPageEvent(int levelId, string pageId, int levelScore, bool success, bool completed) {
		try {
			JSONObject evt = null;
			if (UsersController.Instance.UserTO != null) {
				evt = xAPIEventHelper.createExitPage (
					levelId
					, pageId
					, levelScore
					, success
					, completed
				);

				if (evt != null) {
					addEventsToQueue (evt.ToString());
				}
			}
		} catch (Exception e) { }
	}

	public void addSubmitEvent(int levelId, string pageId, int levelScore, bool success, bool completed) {
		try {
			JSONObject evt = null;
			if (UsersController.Instance.UserTO != null) {
				evt = xAPIEventHelper.createSubmit (
					levelId
					, pageId
					, levelScore
					, success
					, completed
				);

				if (evt != null) {
					addEventsToQueue (evt.ToString());
				}
			}
		} catch (Exception e) { }
	}


}
