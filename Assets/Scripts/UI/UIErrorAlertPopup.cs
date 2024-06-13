using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIErrorAlertPopup : MonoBehaviour {

	[HideInInspector]
	public bool doLogut = false;

/*
	void Start () { }
	void Update () { }
*/
	public void init(Sprite image)
	{

	}


	public void onCloseClick()
	{
		if (doLogut == true) {
			UsersController.Instance.logout();
		}
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
		if (pop != null) {
			pop.PopOut (true);
		} else {
			Destroy (gameObject);
		}
	}


}
