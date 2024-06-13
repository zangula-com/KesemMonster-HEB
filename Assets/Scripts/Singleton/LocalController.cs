using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocalController : MonoBehaviour {
	public static LocalController Instance;


	public Dictionary<string, Dictionary<string, VoiceTutorialTextTO>> voiceTutorials { get; set;	}

	void Awake () {
		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad (gameObject);
			SingletonLoader.CheckSingleton();
		} else if (Instance != this) {
			Destroy (gameObject);
		}
	}

	void Start () {
		loadXML ();
	}


	public void init()
	{

	}

	public void loadXML()
	{
		StartCoroutine (XMLTool.LoadLocalXML ());
	}

}
