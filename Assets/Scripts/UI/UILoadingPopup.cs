using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UILoadingPopup : MonoBehaviour {

	public GameObject mNextPanelToShow;
	// Use this for initialization


	public delegate void ConfirmDelegate();
	public ConfirmDelegate onConfirm;

	void OnEnable(){
		if (GameplayController.Instance != null) {
			GameplayController.Instance.IsPausePopup = true;	
		}
	}

	void Update () {
		if (Input.GetKeyDown (KeyCode.Escape)) {
			Cancel ();
		}
	}

	public void Cancel() {
		Destroy (gameObject);
	}

	public void popOut()
	{
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
		if (pop != null) {
			pop.PopOut (true);
		} else {
			Destroy (gameObject);
		}	
	}
}
