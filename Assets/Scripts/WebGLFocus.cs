using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class WebGLFocus : MonoBehaviour, IPointerDownHandler {

/*
	void Start () { }
	void Update () { }
*/

	public void OnPointerDown(PointerEventData data)
	{

		LogConntroller.Instance.Log ("onFiledFocus");

		#if UNITY_WEBGL && !UNITY_EDITOR
			WebGLInput.captureAllKeyboardInput = true;	
		#endif
	}

}
