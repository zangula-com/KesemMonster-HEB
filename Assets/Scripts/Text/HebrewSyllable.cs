using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HebrewSyllable : MonoBehaviour {
	public float syllablewidth;


	WordProperties _propertie;


	public WordProperties propertie{
		get { 
			return _propertie;
		}
	}

/*
	void Start () {

	}
	
	void Update () {
		
	}
*/
	public void init(WordProperties propertie)
	{
		string[] ar = splitWord (propertie.text);

		_propertie = propertie;
		syllablewidth = 0f;

		foreach (string str in ar) {
			char fileName = str [0];
			GameObject orig = Resources.Load ("Gameplay/Letters/" + fileName.ToString ()) as GameObject;
			if (orig != null) {
				GameObject go = Instantiate (orig, transform) as GameObject;
				HebrewLetter l = go.GetComponent<HebrewLetter> ();
				l.letter = str;
				l.init (_propertie.color, _propertie.outlineColor);
				l.addImage ();
				syllablewidth += l.width;
			}
		}

		HebrewLetter[] arr = gameObject.GetComponentsInChildren<HebrewLetter> ();
		float lastX = syllablewidth / 2;
		for (int i = 0; i < arr.Length; i++) {
			HebrewLetter ltr = arr [i];

			ltr.transform.localPosition = new Vector3 (
				lastX - (ltr.width / 2f),
				ltr.transform.localPosition.y,
				ltr.transform.localPosition.z
			);
			lastX -= ltr.width;
		}
	}


	public bool isEnabled
	{
		set {
			gameObject.SetActive (value);
		}
	}


	public Color color
	{
		set {
			_propertie.color = value;
			HebrewLetter[] letters = gameObject.GetComponentsInChildren<HebrewLetter> ();
			foreach (HebrewLetter letter in letters) {
				letter.color = value;
			}
		}
		get { 
			return _propertie.color;
		}

	}

	public Color outlineColor
	{
		set { 
			_propertie.outlineColor = value;
			HebrewLetter[] letters = gameObject.GetComponentsInChildren<HebrewLetter> ();
			foreach (HebrewLetter letter in letters) {
				letter.outlineColor = _propertie.outlineColor;
			}
		}
		get { 
			return _propertie.outlineColor;
		}
	}

	public void	blink(Color color, Vector3 scale) {
		if (color != null) {
			HebrewLetter[] letters = gameObject.GetComponentsInChildren<HebrewLetter> ();
			foreach (HebrewLetter letter in letters) {
				letter.color = color;
			}
			this.transform.localScale = scale;
		}
	}

	public void addImage() {
//		Image img = gameObject.AddComponent<Image> ();
//		img.color = Color.gray;

		RectTransform rectTransform = transform as RectTransform;
		rectTransform.sizeDelta = new Vector2 ( syllablewidth, 10f);
	}

	public static string[] splitWord(string word)
	{
		List<string> spletedWord = new List<string> ();

		string str = string.Empty;

		for (int i = 0; i < word.Length; i++) {
			if (! RTL.punctuation.Contains (word [i].ToString())) {
				if (str.Length > 0) {
					spletedWord.Add (str);
				}
				str = string.Empty;
			}
			str += word [i];
		}
		if (str.Length > 0) {
			spletedWord.Add (str);
		}
		return spletedWord.ToArray();
	}

}
