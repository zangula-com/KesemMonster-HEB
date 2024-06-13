using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Reverse : MonoBehaviour {

	// Use this for initialization
	void Start () {
		Text txt = gameObject.GetComponent<Text> ();
		if(txt != null) {
			if (HebrewSupport.IsHebrew (txt.text)) {
				txt.text = HebrewSupport.Reverse(txt.text);
			}
		}
	}


}