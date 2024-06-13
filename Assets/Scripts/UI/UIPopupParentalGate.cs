using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPopupParentalGate : MonoBehaviour {

	public Action onSucsess;
	public Action onFail;

	public QuestionTO[] questions;
	public Text txtQuestion;

	public Text txtAnswer_1;
	public Text txtAnswer_2;
	public Text txtAnswer_3;
	public Text txtAnswer_4;

	public Button btnAnswer_1;
	public Button btnAnswer_2;
	public Button btnAnswer_3;
	public Button btnAnswer_4;


	public GameObject worngAnswerPopup;

	QuestionTO currentQuestion;

	// Use this for initialization
	void Start () {
		
	}

	void OnEnable() {
		init ();
	}


	// Update is called once per frame
	void Update () {
		
	}



	void init ()
	{
		currentQuestion =  questions[UnityEngine.Random.Range (0, questions.Length)];

		worngAnswerPopup.SetActive (false);

		txtQuestion.text = currentQuestion.Question;

		txtAnswer_1.text = currentQuestion.Answer_1.ToString();
		txtAnswer_2.text = currentQuestion.Answer_2.ToString();
		txtAnswer_3.text = currentQuestion.Answer_3.ToString();
		txtAnswer_4.text = currentQuestion.Answer_4.ToString();

		btnAnswer_1.interactable = true;
		btnAnswer_2.interactable = true;
		btnAnswer_3.interactable = true;
		btnAnswer_4.interactable = true;

	}

	public void OnClick(int answerIndex)
	{
		btnAnswer_1.interactable = false;
		btnAnswer_2.interactable = false;
		btnAnswer_3.interactable = false;
		btnAnswer_4.interactable = false;

		if (answerIndex == currentQuestion.TrueAnswerIndex) {
			if (onSucsess != null) {
				onSucsess ();
			}
			close();
		} else {
			if (onFail != null) {
				onFail();
			}
			init ();
			worngAnswerPopup.SetActive (true);
		}
	}

	public void close()
	{
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
		if (pop != null) {
			pop.PopOut (true);
		} else {
			Destroy (gameObject);
		}
	}

}

[System.Serializable]
public class QuestionTO {
	public string Question;
	public int TrueAnswerIndex;

	public string Answer_1;
	public string Answer_2;
	public string Answer_3;
	public string Answer_4;

}
