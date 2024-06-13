using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HebrewInputFiled : MonoBehaviour {

	public InputField textField;
	public Text MainFiled;
	public Text ShowFiled;


	TextAnchor initAnchor;

	// Use this for initialization
	void Start () {
		
		Color c = MainFiled.color;

		if(ShowFiled != null) {
			MainFiled.color = new Color (0f, 0f, 0f, 0f);
			ShowFiled.color = c;
		}

		initAnchor = MainFiled.alignment;
	}
	
	// Update is called once per frame
	void Update () {

		if (HebrewSupport.IsHebrew (textField.text)) {
			if (ShowFiled != null) {
				ShowFiled.text = HebrewSupport.Reverse (textField.text);
				ShowFiled.alignment = HebrewSupport.FixAlign (initAnchor);
			}
			if (MainFiled != null) {
				MainFiled.alignment = HebrewSupport.FixAlign (initAnchor);
			}
//			textField.customCaretColor = false;
		} else {
			if (ShowFiled != null) {
				ShowFiled.text = textField.text;
				ShowFiled.alignment = initAnchor;
			}
			if (MainFiled != null) {
				MainFiled.alignment = initAnchor;
			}
//			textField.customCaretColor = true;
		}

	}


}
