using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIConfirmationPopup : MonoBehaviour {

	public GameObject mNextPanelToShow;
	// Use this for initialization


	public delegate void ConfirmDelegate();
	public ConfirmDelegate onConfirm;

	public Image title;
	public AudioClip sndRUShure;



	[HideInInspector]
	public Sprite alternativeTitle;


	void OnEnable(){
		if (GameplayController.Instance != null) {
			GameplayController.Instance.IsPausePopup = true;	
		}

		AudioController.Instance.PlaySound ( sndRUShure );
	}


	void Update () {
		if (Input.GetKeyDown (KeyCode.Escape)) {
			Cancel ();
		}
	}


	public void init()
	{
		if (alternativeTitle != null && title != null) {
			title.sprite = alternativeTitle;
		}
	}


	public void Confirm(){
//		UIController.Instance.ClosePopup (gameObject);
		if (mNextPanelToShow != null) {
			UIController.Instance.ShowPanel (mNextPanelToShow);
		}
		if (onConfirm != null) {
			onConfirm();
			onConfirm = null;
		}
		Destroy (gameObject);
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
