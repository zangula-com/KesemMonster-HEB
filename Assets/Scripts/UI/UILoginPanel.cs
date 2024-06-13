using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Text;

public class UILoginPanel : MonoBehaviour {

	public Action OnSuccess;

	public InputField FieldUserName;
	public InputField FieldUserPassword;

	public Image ErrorImage;

	public GameObject ErrorUserPass;
	public GameObject ErrorEmptyUserPass;
	public GameObject ErrorSubscription;

	public Button ButtonConnect;
	public Button ButtonPassword;


	public Color TextFiled_DefaultColor = Color.white;
	public Color TextFiled_FocusColor = Color.white;

	EventSystem system;

	// Use this for initialization
	void Start () {
		if (FieldUserName != null) {
			FieldUserName.text = SaveStatController.Instance.UserName;
		}
		#if !UNITY_WEBGL
		if (FieldUserPassword != null) {
			FieldUserPassword.text = SaveStatController.Instance.UserPassword;
		}
		#endif

		setActive (ErrorUserPass, false);
		setActive (ErrorEmptyUserPass, false);
		setActive (ErrorSubscription, false);

		system = EventSystem.current;

		if (string.IsNullOrEmpty(FieldUserName.text)) {
			system.SetSelectedGameObject (FieldUserName.gameObject, new BaseEventData (system));
		} else if (string.IsNullOrEmpty(FieldUserPassword.text)) {
			system.SetSelectedGameObject (FieldUserPassword.gameObject, new BaseEventData (system));
		}
	}

	// Update is called once per frame
	void Update () {

		if (Input.GetKeyDown (KeyCode.Tab)) {

			if (FieldUserPassword.isFocused) {
				system.SetSelectedGameObject (FieldUserName.gameObject, new BaseEventData (system));
			} else {
				system.SetSelectedGameObject (FieldUserPassword.gameObject, new BaseEventData (system));
			}
		} else if (Input.GetKeyDown (KeyCode.Return) || Input.GetKeyDown (KeyCode.KeypadEnter)) {
			if (!string.IsNullOrEmpty (FieldUserName.text) && !string.IsNullOrEmpty (FieldUserPassword.text)) {
				OnLoginClick ();
			}
		}

		if (FieldUserPassword.isFocused) {
			FieldUserPassword.image.color = TextFiled_FocusColor;
			FieldUserName.image.color = TextFiled_DefaultColor;

		} else if (FieldUserName.isFocused) { 
			FieldUserPassword.image.color = TextFiled_DefaultColor;
			FieldUserName.image.color = TextFiled_FocusColor;
		} else {
			FieldUserPassword.image.color = TextFiled_DefaultColor;
			FieldUserName.image.color = TextFiled_DefaultColor;
		}
	}

	public void OnCloseClick()
	{
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
//		pop.doDestroyOnDone = true;
		pop.PopOut (true);
	}

	public void OnLoginClick()
	{
		//setActive (ErrorImage, false);
		setActive (ErrorUserPass, false);
		setActive (ErrorEmptyUserPass, false);
		setActive (ErrorSubscription, false);

		if (FieldUserName.text.Length > 0 && FieldUserPassword.text.Length > 0) {
			interactableButtons (false);
			LoginHelper.Login (onLoginResponse, FieldUserName.text, FieldUserPassword.text);
		} else {
			setActive (ErrorEmptyUserPass, true);
		}

	}

	void setActive (GameObject go, bool val) {
		if(go != null) {
			go.SetActive (val);
		}
	}

	public void OnForgetPasswordClick()
	{
		UsersController.Instance.dataConnector.showForgetPasswordPopup ();

//		string url = "http://ebag.cet.ac.il/";
//		Application.OpenURL (url);
//		Application.ExternalEval("window.open(\"" + url + "\");"); 
	}

	public void OnMinistryEducationClick()
	{
		string url = "https://lgn.edu.gov.il/nidp/wsfed/ep?id=2&sid=0&option=credential&sid=0";
//		Application.OpenURL (url);
		Application.ExternalEval("window.open(\"" + url + "\");"); 
	}

	void onLoginResponse(LoginErrors result)
	{
        LoggerUtils.LogMessage("On UILoginData.onLoginResponse - 10 - " + result.ToString());

        LogConntroller.Instance.Log ("onLoginResponse: " + result.ToString());

		setActive (ErrorUserPass, false);
		setActive (ErrorEmptyUserPass, false);
		setActive (ErrorSubscription, false);

		if (result == LoginErrors.None) {
            LoggerUtils.LogMessage("On UILoginData.onLoginResponse - 20 -> No Errors");
			string userName = ConvertHeb(FieldUserName.text);
			//Analitics.Instance.treckEvent(AnaliticsCategory.Login, "ofek", userName);
			StartCoroutine (waitFroUserData());
		} else {
            LoggerUtils.LogMessage("On UILoginData.onLoginResponse - 40 -> Errors");
            if (FieldUserPassword != null) {
				FieldUserPassword.text = "";
			}
			if (result == LoginErrors.UserPassword) {
				setActive (ErrorUserPass, true);
			} else if (result == LoginErrors.Subscription) {
				UsersController.Instance.logoutWithDelay (0.3f);
				setActive (ErrorSubscription, true);
			}
		}
		interactableButtons (true);
	}

	IEnumerator waitFroUserData() {
        LoggerUtils.LogMessage("On UILoginPanel.waitFroUserData - 10");

        while (! UsersController.Instance.IsUserDataReady) {

			yield return new WaitForEndOfFrame ();
			// Debug.Log ("NotReady");
            LoggerUtils.LogMessage("On UILoginPanel.waitFroUserData - 15 - Not Ready");
        }

		if (OnSuccess != null) {
            LoggerUtils.LogMessage("On UILoginPanel.waitFroUserData - 20 - Success");

            LogConntroller.Instance.Log ("onLoginResponse: OnSuccess ()");
			OnSuccess ();
		} else {
            LoggerUtils.LogMessage("On UILoginPanel.waitFroUserData - 40 - Close Click");
            OnCloseClick ();
		}
		yield return null;
	}
	private string ConvertHeb(string str)
	{
		char[] charArr = str.ToCharArray();
		StringBuilder sb = new StringBuilder();

			for (int i = 0; i < charArr.Length; i++)
		{
			if (charArr[i] <= 'ת' && charArr[i] >= 'א')
			{
				
				charArr[i] = (char)(charArr[i] - 'א');
				sb.Append("<H>" + (byte)charArr[i] + "</H>");
			}
			else
			{
				sb.Append(charArr[i]);
			}
		}
		return sb.ToString();
	}
	void interactableButtons(bool val)
	{
		if (ButtonConnect != null) {
			ButtonConnect.interactable = val;
		}
		if (ButtonPassword != null) {
			ButtonPassword.interactable = val;
		}
	}

}
