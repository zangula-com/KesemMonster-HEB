using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UINoNetworkController : MonoBehaviour {

//	Button CloseButton;


	void Start () {
//		CloseButton = gameObject.GetComponentInChildren<Button> ();
	}

/*
	void OnEnable() { }
	void OnDisable() { }
	void Update () { }
*/
	public void onCloseClick()
	{
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
		if (pop != null) {
			pop.PopOut (true);
		} else {
			Destroy (gameObject);
		}
	}


}
