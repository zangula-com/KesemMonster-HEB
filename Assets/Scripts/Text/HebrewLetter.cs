using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HebrewLetter : MonoBehaviour {
	public GameObject Main;

	public string letter;
	public float width = 0f;

//	Dictionary<string, GameObject> objects;
	Dictionary<char, GameObject> objects;
	Color _color = Color.black;
	Color _outlineColor = Color.black;

/*
	void Start () {

	}

	void Update () {
		
	}
*/


	public void init(Color color, Color outlineColor)
	{
		if (color != Color.clear) {
			_color = color;
		}
		if (outlineColor != Color.clear) {
			_outlineColor = outlineColor;
		}

//		objects = new Dictionary<string, GameObject> ();
		objects = new Dictionary<char, GameObject> ();

		foreach (Transform child in transform)
		{
			if (child.gameObject != Main) {
				child.gameObject.SetActive(false);
//				objects.Add (child.gameObject.name, child.gameObject);

				string newNeme = child.gameObject.name.Replace ("c_", "");
				foreach (char ch in newNeme) {

					if (!objects.ContainsKey (ch)) {
						objects.Add (ch, child.gameObject);
					}
				}
			}
		}

		foreach (char c in letter) {
			if (objects.ContainsKey (c)) {
				objects [c].SetActive (true);
				Text t = objects [c].GetComponent<Text> ();
				if (t != null) {
					t.color = _color;
				}
				Outline o = objects [c].GetComponent<Outline> ();
				if (o != null) {
					o.effectColor = _outlineColor;
				}
			}
/*
			string key = "c_" + c.ToString ();
			if (objects.ContainsKey (key)) {
				objects [key].SetActive (true);
				Text t = objects [key].GetComponent<Text> ();
				if (t != null) {
					t.color = _color;
				}
				Outline o = objects [key].GetComponent<Outline> ();
				if (o != null) {
					o.effectColor = _outlineColor;
				}
			}
*/
		}

		RectTransform theBarRectTransform = Main.transform as RectTransform;
		width = (theBarRectTransform.sizeDelta.x / 3f);

	}

	public void addImage() {
//		Image img = gameObject.AddComponent<Image> ();
//		img.color = Color.red;

		RectTransform theBarRectTransform = Main.transform as RectTransform;
		RectTransform rectTransform = transform as RectTransform;
		rectTransform.sizeDelta = new Vector2 ( theBarRectTransform.sizeDelta.x, 5);
	}

	public Color color {
		set {
			if (value != Color.clear) {
				_color = value;
			}
			Text[] texts = gameObject.GetComponentsInChildren<Text> ();
			foreach (Text t in texts) {
				t.color = _color;
			}
		}
		get { 
			return _color;
		}
	}

	public Color outlineColor
	{
		set {
			_outlineColor = value;
			Outline[] outlines = gameObject.GetComponentsInChildren<Outline> ();
			foreach (Outline t in outlines) {
				t.effectColor = value;
			}
		}
		get { 
			return _outlineColor;
		}
	}




}
