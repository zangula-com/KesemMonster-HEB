using System;
using System.Collections;
using System.Text;
using UnityEngine;

public class IDMLoginHelper : MonoBehaviour
{

#if !UNITY_WEBGL
	Action<LoginErrors> _callBack;
	CETUserTO _userTO;
	UniWebView _webView;
	bool _isReady = false;
	bool _isHidden = false;

	private string _lastURL = "";

	private void Update()
	{
		if (_webView == null)
			return;

		if (_webView.Url != _lastURL)
		{
			_lastURL = _webView.Url;
			LogConntroller.Instance.Log(_lastURL);
		}

		if (!_isHidden)
		{
			if (_lastURL == GameAssets.URL_IDMreturnURLSuccess)
			{
				LogConntroller.Instance.Log("SUCCESS");
				_webView.Alpha = 0f;
				_isHidden = true;
			}
		}
	}

	void createBaseWebView(UniWebView.PageFinishedDelegate onLoadComplete, string url)
	{
		UniWebView.SetWebContentsDebuggingEnabled(GameAssets.Instance.DEBUG_ACTIVE);
		_webView = gameObject.AddComponent<UniWebView>();

		_webView.SetShowToolbar(true);

		// Fix - moving url to load -------------------------------
		string urlToLoad = url + "?&ver=" + DateTime.Now.Ticks;
		//string urlToLoad = url ;
		//_webView.Url = url + "?&ver=" + DateTime.Now.Ticks;
		// -------------------------------------------------------

		LogConntroller.Instance.Log(_webView.Url);

		//		_webView.insets = new UniWebViewEdgeInsets(UniWebViewHelper.screenHeight / 4, 0, 0, 0);
		// TODO: Removed this for now
		//_webView.insets = new UniWebViewEdgeInsets(0, 0, 0, 0);


		if (onLoadComplete != null)
		{
			_webView.OnPageFinished += onLoadComplete;
		}
		
		// Handle manual close (X button, back gesture, etc.)
		_webView.OnShouldClose += OnWebViewShouldClose;
		
		_webView.Alpha = 1;
		_isHidden = false;
		StartCoroutine(Delay(2, () => {

		}));
		LogConntroller.Instance.Log("CLEAN CACHE");
		_webView.CleanCache();
		UniWebView.ClearCookies();
		_webView.SetBackButtonEnabled(false);
		_webView.Load(urlToLoad);
		Invoke("onTimeout", 60*5); // Call timeout handler instead of direct destroy
	}

	private IEnumerator Delay(float time, Action cb)
	{
		yield return new WaitForSeconds(time);
		if (cb != null)
		{
			cb.Invoke();
		}
	}
	void OnReceivedMessageBase(UniWebView webView, UniWebViewMessage message)
	{
		LogConntroller.Instance.Log("OnReceivedMessageBase - '" + message.Path + "'");
		if (message.Path == "close")
		{
			_webView = null;
			destroy();
		}
		else if (message.Path == "show")
		{
			_webView.Alpha = 1f;
		}
	}

	void OnReceivedMessageLogout(UniWebView webView, UniWebViewMessage message)
	{
		OnReceivedMessageBase(webView, message);
		//	_webView.OnMessageReceived -= OnReceivedMessageLogout;
		if (message.Path == "close")
		{
			_webView = null;
			destroy();
		}
	}

	bool OnWebViewShouldClose(UniWebView webView)
	{
		LogConntroller.Instance.Log("OnWebViewShouldClose - User manually closed webview");
		// Return true to allow closing, this will trigger destroy() via the callback system
		destroy();
		return true;
	}

	void onTimeout()
	{
		LogConntroller.Instance.Log("IDM Login timeout after 60 seconds");
		destroy();
	}

	#region login
	public void login(Action<LoginErrors> callBack)
	{
		_callBack = callBack;
		LogConntroller.Instance.Clear();
		createBaseWebView(OnLoginLoadComplete, "https://docs.uniwebview.com/guide/");
		_webView.OnMessageReceived += OnReceivedMessageLogin;
	}

	void OnLoginLoadComplete(UniWebView webView, int statusCode, string errorMessage)
	{
		_webView.OnPageFinished -= OnLoginLoadComplete;
		bool success = statusCode >= 200 && statusCode < 300;
		if (success)
		{
			StartCoroutine(WaitForChangeInURL(webView, () =>
			{
				webView.Show(true, UniWebViewTransitionEdge.None,
				 0.4f
				 );

			}));
			LogConntroller.Instance.Log("UniWebView:OnLoginLoadComplete - '" + errorMessage + "'");


			//StartCoroutine(WaitForWebToLoad(webView));
		}
		else
		{
			LogConntroller.Instance.Log("UniWebView:OnLoginLoadComplete - fail - '" + errorMessage + "'");
			destroy();
		}
	}
	private IEnumerator WaitForChangeInURL(UniWebView webView, Action cb)
	{

		yield return new WaitForSeconds(3f);
		if (webView.Url.Contains("start.html")) // still on first URL (need the next one)
		{
            // Destroys web view
			_webView.OnMessageReceived -= OnReceivedMessageLogin;
			_webView.Hide();
			Destroy(_webView);
			StopAllCoroutines();
            // Redo login
			login(_callBack);
		
			yield break;
		}
		yield return new WaitForSeconds(2f);
        // Assuming went to second URL (no "Start.html" in url)
        // cb (callback) would show webview
		if (cb != null)
		{
			cb.Invoke();
		}

	}

	private IEnumerator WaitForWebToLoad(UniWebView webView)
	{
		yield return new WaitForSeconds(10);


		if (webView.Url.Contains("start.html"))
		{
			_webView.OnMessageReceived -= OnReceivedMessageLogin;
			_webView.Hide();
			Destroy(_webView);
			login(_callBack);
		}
	}
	void onSubscriptionResponse(LoginErrors res)
	{
		LoggerUtils.LogMessage("On IDMLoginHelper.onSubscriptionResponse - 10 - " + res.ToString());


		LogConntroller.Instance.Log("onSubscriptionResponse - " + res.ToString());
		if (res == LoginErrors.None)
		{

			LoggerUtils.LogMessage("On IDMLoginHelper.onSubscriptionResponse - 40 - No Errors");
			UsersController.Instance.isIDMLogin = true;

			UsersController.Instance.OnLoadData += onUserDataLoaded;
			UsersController.Instance.UserTO = _userTO;
			UsersController.Instance.UserId = _userTO.userID;

			SaveStatController.Instance.UserPassword = string.Empty;
			SaveStatController.Instance.SchoolId = string.Empty;
			SaveStatController.Instance.UserTO = _userTO;
			SaveStatController.Instance.LastLogin = DateTime.Now;
		}
		else
		{
			LoggerUtils.LogMessage("On IDMLoginHelper.onSubscriptionResponse - 140 - Errors -> Logout");
			Logout();
			_callBack(res);
			_callBack = null;
			Invoke("destroy", 5f);
		}
	}

	void onUserDataLoaded()
	{
		UsersController.Instance.OnLoadData -= onUserDataLoaded;
		_callBack(LoginErrors.None);
		_callBack = null; // Prevent multiple calls
		LogConntroller.Instance.Log("onUserDataLoaded");
		//		_webView.alpha = 0f;
		_webView.Hide();
		Invoke("destroy", 5f);
	}

	void OnReceivedMessageLogin(UniWebView webView, UniWebViewMessage message)
	{
		OnReceivedMessageBase(webView, message);
		_webView.OnMessageReceived -= OnReceivedMessageLogin;
		if (message.Path == "sessioninfo")
		{
			string json = WWW.UnEscapeURL(message.Args["user"]);

			LogConntroller.Instance.Log(json);

			_userTO = new CETUserTO();
			LogConntroller.Instance.Log("sessionInfo -  0");
			try
			{
				JsonUtility.FromJsonOverwrite(json, _userTO);
			}
			catch (Exception e)
			{
				LogConntroller.Instance.Log("sessionInfo Error: " + e.Message + "\n\n" + json + "\n\n");
				destroy();
			}
			LogConntroller.Instance.Log("sessionInfo -  1");

			HandleUserData(json);

			//			destroy ();
		}
	}

	private void HandleUserData(string json)
	{
		CancelInvoke("CheckCookieRepeat");

		if (_userTO != null && !string.IsNullOrEmpty(_userTO.userID))
		{

			if (GameAssets.Instance.DEBUG_ACTIVE && GameAssets.Instance.DEBUG_SKIP_SUBSCRIPTION)
			{
				LogConntroller.Instance.Log("sessionInfo -  2");
				onSubscriptionResponse(LoginErrors.None);
			}
			else
			{
				LogConntroller.Instance.Log("sessionInfo -  3 [" + _userTO.schools.Length + "]");

				if (_userTO.schools.Length > 1)
				{
					if (_webView != null)
					{
						_webView.Hide();

						Destroy(_webView);
						_webView = null;
					}
					//Analitics.Instance.treckEvent(AnaliticsCategory.Login, "edu", _userTO.userID);
					SceneController.Instance.ShowLoginPopup(onSetSchoolResponse, _userTO);
				}
				else
				{
					UsersController.Instance.dataConnector.isSubscription(onSubscriptionResponse, "", "", _userTO);
				}
			}
		}
		else
		{
			LogConntroller.Instance.Log("sessionInfo -  4");
			onSubscriptionResponse(LoginErrors.UserPassword);
		}
	}

	void onSetSchoolResponse(CETUserTO user)
	{
		UsersController.Instance.dataConnector.isSubscription(onSubscriptionResponse, "", "", user);

	}

	#endregion

	#region logout
	public void logout()
	{
		LogConntroller.Instance.Clear();

		createBaseWebView(OnLogoutLoadComplete, GameAssets.URL_IDM_LOGOUT);

		_webView.OnMessageReceived += OnReceivedMessageLogout;
	}

	void OnLogoutLoadComplete(UniWebView webView, int statusCode, string errorMessage)
	{
		//	_webView.OnPageFinished -= OnLogoutLoadComplete;
		bool success = statusCode >= 200 && statusCode < 300;
		if (success)
		{
			LogConntroller.Instance.Log("UniWebView:OnLogoutLoadComplete - '" + errorMessage + "'");
			//			webView.Show();
			if (webView != null)
			{
				webView.Hide();
			}
			//			webView.alpha = 0f;
			UsersController.Instance.isIDMLogin = false;
			//	Invoke ("destroy", 5f);
		}
		else
		{
			LogConntroller.Instance.Log("UniWebView:OnLogoutLoadComplete - fail - '" + errorMessage + "'");
			destroy();
		}
	}

	void onLogoutScriptDone(UniWebView webView, string result)
	{
		//TODO: commented this out because cause issue and not needed
		/*
		webView.EvaluateJavaScript -= onLogoutScriptDone;
        LogConntroller.Instance.Log("onLogoutScriptDone - '" + result + "'");
        */
	}

	#endregion


	void destroy()
	{
		// Cancel any pending timeout
		CancelInvoke("onTimeout");
		
		if (_webView != null)
		{
			_webView.OnMessageReceived -= OnReceivedMessageLogin;
			_webView.OnMessageReceived -= OnReceivedMessageLogout;
			_webView.OnPageFinished -= OnLoginLoadComplete;
			_webView.OnPageFinished -= OnLogoutLoadComplete;
			_webView.OnShouldClose -= OnWebViewShouldClose;
		}

		// Call the callback with error before destroying
		if (_callBack != null)
		{
			_callBack(LoginErrors.System); // System error for timeout/cancellation
			_callBack = null; // Prevent multiple calls
		}

		Destroy(gameObject);
	}
#endif

	#region static
	public static GameObject Login(Action<LoginErrors> callBack)
	{
		GameObject IDMHelperGO = null;
#if !UNITY_WEBGL
		IDMHelperGO = new GameObject("IDMHelperGO_" + System.DateTime.Now.Ticks);
		IDMLoginHelper ca = IDMHelperGO.AddComponent<IDMLoginHelper>();
		ca.login(callBack);
#endif
		return IDMHelperGO;
	}

	public static GameObject Logout()
	{
		GameObject IDMHelperGO = null;
#if !UNITY_WEBGL
		IDMHelperGO = new GameObject("IDMHelperGO_" + System.DateTime.Now.Ticks);
		IDMLoginHelper ca = IDMHelperGO.AddComponent<IDMLoginHelper>();
		ca.logout();
#endif
		return IDMHelperGO;
	}

	/*
    public static void LongLog(string s)
    {
        int chunkSize = 500;
        for (int i = 0; i < s.Length; i += chunkSize)
        {
            Debug.Log(s.Substring(i, Math.Min(s.Length - i, chunkSize)));
        }
    }*/

	#endregion

}
