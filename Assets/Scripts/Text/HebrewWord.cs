using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HebrewWord : MonoBehaviour {

	public float wordWidth;

	List<HebrewSyllable> syllables;
	int firstSyllableIndex = 0;
	float mDefaultSize = 1f;

	Coroutine blinkCoroutine;

/*
	void Start () {
		
	}
	void Update () {
		
	}
*/

	public void init(List<WordProperties> wordProperties)
	{
		wordWidth = 0;
		firstSyllableIndex = 0;
		syllables = new List<HebrewSyllable>();

		foreach (WordProperties p in wordProperties) {
			addSyllable (p);
		}

		float lastX = wordWidth / 2f;
		foreach (HebrewSyllable syllable in syllables) {
			float x;

			x = lastX - (syllable.syllablewidth / 2f);

			Vector3 pos = new Vector3(x ,0f ,0f );
			syllable.transform.localPosition = pos;
		
			lastX -= syllable.syllablewidth;
		}
	}

	void addSyllable(WordProperties propertie){
		if (propertie!= null && !string.IsNullOrEmpty (propertie.text)) {
			GameObject ga = new GameObject ("MySyllable", typeof(RectTransform));
			ga.transform.SetParent (transform);
			ga.transform.localScale = Vector3.one;
			HebrewSyllable hebrewWord = ga.AddComponent<HebrewSyllable> ();
			hebrewWord.init (propertie);
			hebrewWord.addImage ();
			hebrewWord.color = propertie.color;
			wordWidth += hebrewWord.syllablewidth;
			syllables.Add (hebrewWord);
		}
	}

	public Color color
	{
		set {
			foreach (HebrewSyllable syllable in syllables) {
				syllable.color = value;
			}
		}

	}

	public Color outlineColor
	{
		set { 
			foreach (HebrewSyllable syllable in syllables) {
				syllable.outlineColor = value;
			}
		}
	}

	public void setFirstSyllableColor(Color color)
	{
		if (syllables.Count > firstSyllableIndex) {
			HebrewSyllable syllable = syllables [firstSyllableIndex];
			if (syllable != null) {
				syllable.color = color;	
				firstSyllableIndex++;
			}
		}
	}


	public void	blink(float delay) {
		blink (delay, Color.clear);
	}

	public void	blink(float delay, Color color) {
		if (blinkCoroutine != null) {
			StopCoroutine (blinkCoroutine);
		}
		blinkCoroutine = StartCoroutine (BlinkEnumerator (delay, color));
	}


	IEnumerator BlinkEnumerator(float delay, Color color, float speed = 3f)
	{
		HebrewSyllable[] words = gameObject.GetComponentsInChildren<HebrewSyllable> ();
		float[] scales = new float[] { mDefaultSize * 1.4f, mDefaultSize * 1f }; 

		if (delay > 0f) {
			yield return new WaitForSeconds (delay);
		}

		foreach (HebrewSyllable syllable in words) {
			
			if (syllable.propertie.blinking == true) {
				syllable.blink (color, new Vector3(mDefaultSize * 1, mDefaultSize * 1, mDefaultSize * 1));
				foreach (float destScale in scales) {
					Vector3 startScale = syllable.transform.localScale;
					Vector3 endScale = new Vector3 (destScale, destScale, destScale);
					for (float t = 0; t <= 1; t += speed * Time.deltaTime) {
						syllable.blink (color, Vector3.Lerp (startScale, endScale, t * t));
						yield return null;
					}
					syllable.blink (color, endScale);
				}
				yield return new WaitForSeconds (0.1f);
			}
			syllable.blink (color, syllable.transform.localScale);
		}
	}










}



public class WordProperties
{
	public string text;
	public Color color;
	public Color outlineColor;
	public bool blinking;

}

