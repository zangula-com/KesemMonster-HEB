using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SimpleJSON;

public class CETDataController : MonoBehaviour, ISGANetReqHandlerClient {
	public static CETDataController Instance = null;

	public delegate void CETResponseDelegate(ICETData response);


	enum ServerServise
	{
		authenticateUser = 1,
		subscription = 2,
		setUserClientSessionSchool = 3
	}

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

	public void init () {

	}

    /*
        void Start () { }
        void Update () { }
    */

    #region Request
    void SendRequest(ServerServise Servise, CETResponseDelegate CETResponse, ICETData Response, string jsonData)
    {
        LoggerUtils.LogMessage("On [CETDataController].SendRequest - 10");///
        try
        {
			string url = string.Empty;

			WWW api = null;


			Dictionary<string,string> headers = new Dictionary<string, string>();
			byte[] pData = null;


			switch(Servise) {
			case ServerServise.subscription:
                    //LoggerUtils.LogMessage("isIDMLogin2:" + UsersController.Instance.isIDMLogin);

                    //if (UsersController.Instance.isIDMLogin)
                    //{
                    //    url = GameAssets.URL_Subscription;
                    //    LoggerUtils.LogMessage("url: " + url);
                    //    pData = null;
                    //    headers.Add("Cookie", jsonData);
                    //}
                    //else
                    {
                        url = GameAssets.URL_Subscription + "?token=" + jsonData;
                        LoggerUtils.LogMessage("url: " + url);
                        pData = null;
                    }
                    break;

//			case ServerServise.setSchool:
//				url = GameAssets.URL_SetSchool;
//				pData = null;
//				headers.Add("Cookie", jsonData);
//				break;
			case ServerServise.authenticateUser:
			default:
				url = GameAssets.URL_User + "/" + Servise.ToString();
                    LoggerUtils.LogMessage("Req URL: " + url);///////////////
                pData = System.Text.Encoding.UTF8.GetBytes(jsonData.ToCharArray());
				headers.Add("Content-Type", "application/json");
				break;
			}

			///POST by IIS hosting...
			api = new WWW(url, pData, headers);

			StartCoroutine(WaitForResponse(Servise, CETResponse, Response, api));
		}
		catch (UnityException ex)
		{
			LoggerUtils.LogMessage(ex.Message); 
			if (CETResponse != null) {
				CETResponse (null);
			}
		}
	}

	IEnumerator WaitForResponse(ServerServise Servise, CETResponseDelegate CETResponse, ICETData Response, WWW www)
	{
		yield return www;

		string txt = "";
		LogConntroller.Instance.Log (www.text);
		if (string.IsNullOrEmpty(www.error)) {
//			txt = Encoding.UTF8.GetString (www.bytes, 3, www.bytes.Length - 3);
			txt = Encoding.UTF8.GetString (www.bytes);

            LoggerUtils.LogError("Servise[" + Servise + "] Response: " + txt);

			try {
				switch (Servise)
				{
				case ServerServise.subscription:
					JsonUtility.FromJsonOverwrite("{\"ok\":" + txt + "}", Response);	
					break;
				case ServerServise.authenticateUser:
				default: 
					JsonUtility.FromJsonOverwrite(txt, Response);	
					break;
				}

			} catch {
				LogConntroller.Instance.Log ("Fail to convert json: " + txt);
				Response = null;
			}
		} else {
			LogConntroller.Instance.Log ("requesr error: " + www.error + "\n" + www.text);
			Response = null;
		}
		if (CETResponse != null) {
			CETResponse (Response);
		}
	}
	#endregion


	#region login
/*
	public void Login(CETResponseDelegate CETResponse, string UserId)
	{
		string json = "{\"AvatarID\":\"" + UserId + "\" \"originURL\": \"ebag.testing.cet.ac.il\"}";

		SendRequest(ServerServise.authenticateUser, CETResponse, new CETUserResponseTO(), json);

//		CETUserTO UserTO = new CETUserTO();
//		UserTO.userID = UserId;

//		SendRequest(ServerServise.authenticateUser, CETResponse, new CETUserResponseTO(), JsonUtility.ToJson(UserTO));
	}
*/
	public void Login(CETResponseDelegate CETResponse, string UserName, string Password)
	{
		//{username: "עומרמורה", password: "123456", originURL: "ebag.testing.cet.ac.il"}

		CETAuthenticateUserTO data = CETAuthenticateUserTO.create (UserName, Password, "ebag.testing.cet.ac.il");

        Dictionary<string, string> reqData = new Dictionary<string, string>();
        //{ "username":"איטןתלמיד1","password":"123456","originURL":"kesemmonsters.cet.ac.il"};
        reqData["username"] = UserName;
        reqData["password"] = Password;
        reqData["originURL"] = "ebag.testing.cet.ac.il";

        string destUrl = "https://ebag.cet.ac.il/api/users//authenticateUser";

        // New way of sending 
        Dictionary<string, object> cData = new Dictionary<string, object>();
        cData["respDelegate"] = CETResponse;// (CETResponseDelegate)clientData["respDelegate"];
        cData["reqSrc"] = "Login";
        SGANetworkRequestsHandler.PreSendPostRequest(destUrl, reqData, client: this, clientData: cData);

        // TODO: old way of sending, changing to new
        //SendRequest(ServerServise.authenticateUser, CETResponse, new CETUserResponseTO(), JsonUtility.ToJson(data));
    }
	#endregion

	#region Subscription
	public void IsSubscription(CETResponseDelegate CETResponse, string tokenId)
	{
        LoggerUtils.LogMessage("On [CETDataController].IsSubscription");///
        //string destUrl = "https://ebag.cet.ac.il/api/users//authenticateUser";
        string destUrl = GameAssets.URL_Subscription + "?token=" + tokenId;
        LoggerUtils.LogMessage("url: " + destUrl);


        // New way of sending 
        Dictionary<string, object> cData = new Dictionary<string, object>();
        cData["respDelegate"] = CETResponse;// (CETResponseDelegate)clientData["respDelegate"];
        cData["reqSrc"] = "ISSubscription";
        Dictionary<string, string> reqData = new Dictionary<string, string>();
       SGANetworkRequestsHandler.PreSendGetRequest(destUrl, this, cData);////
        //SGANetworkRequestsHandler.PreSendPostRequest(destUrl, reqData, client: this, clientData: cData);

        // TODO: old way of sending - changing to new
        //SendRequest(ServerServise.subscription, CETResponse, new CETSubscriptionResponseTO(), tokenId);
	}
	#endregion


	#region SetSchool
	public void SetSchool(CETResponseDelegate CETResponse, string tokenId, string schoolId)
	{
		string json;

		JSONObject jso = new JSONObject ();
		jso ["token"] = tokenId.ToString();
		jso ["schoolID"] = schoolId;

		//		jso ["userLogged"] ["schoolID"] = "dd0964ef-aec7-4751-8aaf-4b8935c83670";
		//		jso ["userLogged"] ["schoolID"] = "008dd1bf-1f8a-44d4-bd83-8e06e45a4180";
		//		jso ["userLogged"] ["schoolID"] = "172e6935-7d3d-4511-bb56-9e724d1047e3";
		//		jso ["userLogged"] ["schoolID"] = "10300a4c-8655-445a-99c6-b918c611af20";

		json = jso.ToString ();
		LoggerUtils.LogMessage("json: " + json);

		SendRequest(ServerServise.setUserClientSessionSchool, CETResponse, new CETSubscriptionResponseTO(), json);
	}

    void ISGANetReqHandlerClient.handleReqResponse(string respCode, string respText, Dictionary<string, object> clientData)
    {
        // TODO - handle response
        LoggerUtils.LogMessage("On CETDataController.handleReqResponse - 10 "+ (string)clientData["reqSrc"]+" - "
            + respCode + " " + respText);//
        ICETData Response;  
        //JsonUtility.FromJsonOverwrite("{\"ok\":" + respText + "}", Response);
        if ((string)clientData["reqSrc"] == "ISSubscription")
        {
            LoggerUtils.LogMessage("On CETDataController.handleReqResponse - 30 - "+ (string)clientData["reqSrc"]  );
            Response = new CETSubscriptionResponseTO();
            JsonUtility.FromJsonOverwrite("{\"ok\":" + respText + "}", Response);
        }
        else if ((string)clientData["reqSrc"] == "Login") 
        {
            LoggerUtils.LogMessage("On CETDataController.handleReqResponse - 70 - " + (string)clientData["reqSrc"]);

            Response = new CETUserResponseTO();
            JsonUtility.FromJsonOverwrite(respText, Response);
        }
        else{

            LoggerUtils.LogMessage("On CETDataController.handleReqResponse - 100 - " + (string)clientData["reqSrc"]);

            Response = new CETUserResponseTO();
            JsonUtility.FromJsonOverwrite(respText, Response);
        }
        CETResponseDelegate CETResponse = (CETResponseDelegate)clientData["respDelegate"];

        LoggerUtils.LogMessage("On CETDataController.handleReqResponse - 130 - " + (string)clientData["reqSrc"]);

        CETResponse(Response);
    }
    #endregion

}
