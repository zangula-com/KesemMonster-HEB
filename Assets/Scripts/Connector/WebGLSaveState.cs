using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class WebGLSaveState : MonoBehaviour, ISaveState {


	#if UNITY_WEBGL
	[DllImport("__Internal")]
	public static extern void AS3_GetUserData(string callBackGameObject, string callBackFunction, string fileName);

	[DllImport("__Internal")]
	public static extern void AS3_SetUserData(string callBackGameObject, string callBackFunction, string fileName, string content);
	#endif


/*
	void Start () { }
	void Update () { }
*/

	public void init() {
	
	}


	public void getUserData (Action<string> callBack, string callBackGameObject, string callBackFunction, string fileName) {
		#if UNITY_WEBGL
		Debug.Log("AS3_getUserData(" + callBackGameObject + ", " + callBackFunction + ", " + fileName + ");");
		WebGLSaveState.AS3_GetUserData (callBackGameObject, callBackFunction, fileName);
		#endif
	}

	public void setUserData (Action<bool> callBack, string callBackGameObject, string callBackFunction, string fileName, string content) {
		#if UNITY_WEBGL
		Debug.Log("AS3_setUserData(" + callBackGameObject + ", " + callBackFunction + ", " + fileName + ", content);");
		WebGLSaveState.AS3_SetUserData (callBackGameObject, callBackFunction, fileName, content);
		#endif
	}


}
