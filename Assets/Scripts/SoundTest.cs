using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SoundTest : MonoBehaviour {



	public bool TryLetter = true;
	public bool TryLetterInWord = true;
	public bool TryWord = true;



	public bool MoveNotUsed = false;


	Dictionary<string, FileInfo> letters = new Dictionary<string, FileInfo>();
	Dictionary<string, FileInfo> words = new Dictionary<string, FileInfo>();


	string logLetter;
	string logLetterInWord;
	string logWord;

	// Use this for initialization
	void Start () {
		MoveNotUsed = false;
	}
	
	// Update is called once per frame
	void Update () {
		
	}



	public void OnEnable() {

		if (MoveNotUsed) {
			loadAllFiles ();
		}

		logLetter = string.Empty;
		logLetterInWord = string.Empty;
		logWord = string.Empty;

		foreach (Level lvl in XMLController.Instance.getLevelList()) {
			for (int sId = 0; sId < lvl.Segments.Length; sId++) {
				PlayCalloutSound (lvl, sId, lvl.Segments[sId]);
			}
		}

		if (TryLetter) {
			Debug.Log (logLetter);
		}
		if (TryLetterInWord) {
			Debug.Log (logLetterInWord);
		}
		if (TryWord) {
			Debug.Log (logWord);
		}

		if (MoveNotUsed) {
			MoveNotUsed = false;
			moveNotRelevantFiles ();
		}
	}

//	List<string> letters = new List<string>();


	void loadAllFiles()
	{
		letters.Clear ();
		words.Clear ();

		DirectoryInfo dir = new DirectoryInfo("Assets/Resources/Sounds/Voice/Letters");
		FileInfo[] info = dir.GetFiles("*.mp3");

		foreach (FileInfo file in info) {
			letters.Add (file.Name.Replace (".mp3", ""), file);
		}

		Debug.Log (letters.Count);


		dir = new DirectoryInfo("Assets/Resources/Sounds/Voice/Words");
		info = dir.GetFiles("*.mp3");

		foreach (FileInfo file in info) {
			words.Add (file.Name.Replace (".mp3", ""), file);
		}

		Debug.Log (words.Count);


	}

	void moveNotRelevantFiles() {
		foreach (FileInfo file in letters.Values) {
			string destinationFile = "C:\\WorkSpace\\KesemMonster\\MOK-Main\\Assets\\Sounds\\Voice\\Letters\\" + file.Name;
			Debug.Log (file.FullName + " --> " + destinationFile);
			System.IO.File.Move(file.FullName, destinationFile);
		}


		foreach (FileInfo file in words.Values) {
			string destinationFile = "C:\\WorkSpace\\KesemMonster\\MOK-Main\\Assets\\Sounds\\Voice\\Words\\" + file.Name;
			Debug.Log (file.FullName + " --> " + destinationFile);
			System.IO.File.Move(file.FullName, destinationFile);
		}
	}

	public void PlayCalloutSound(Level lvl, int segmentId, Segment seg){
		string fileName;
		string url;
		AudioClip voice;
		string word = "";

		switch (lvl.monsterInputType) {
		case MonsterInputType.Letter:
		case MonsterInputType.SoundLetter:

			if (TryLetter) {
				fileName = RTL.CleanLetter (seg.MonsterRequiredLetters [0]);

				if(letters.ContainsKey(fileName)) {
					letters.Remove(fileName);
				}

				url = "Sounds/Voice/Letters/" + fileName;
				voice = Resources.Load (url) as AudioClip;
				if (voice == null) {
					logLetter += "Letter - Sound is missing - '" + /*RTL.Fix*/(fileName) + "'" + " File: level" + (lvl.levelId - 1) + ".xml Segment Id: " + (segmentId + 1) + "\n";
//					Debug.Log ("Letter - Sound is missing - '" + url + "'" + " Level: " + (lvl.levelId - 1) + " Segment Id: " + (segmentId + 1));
				}
			}
			break;

		case MonsterInputType.LetterInWord:
			if (TryLetterInWord) {
//				fileName = ArabicBaseForm.Extract (RTL.CleanLetter (seg.MonsterRequiredLetters [0]));
				fileName = RTL.CleanLetter (
					seg.MonsterRequiredLetters [0],
					(seg.MonsterAllLetters[seg.MonsterAllLetters.Length - 1] == "X")
				);
				if(letters.ContainsKey(fileName)) {
					letters.Remove(fileName);
				}

				url = "Sounds/Voice/Letters/" + fileName;
				voice = Resources.Load (url) as AudioClip;
				if (voice == null) {
					logLetterInWord += "Letter In Word - Sound is missing - '" + seg.MonsterRequiredLetters [0] + "'" + " File: level" + (lvl.levelId - 1) + ".xml Segment Id: " + (segmentId + 1) +  " ( " + url + " )" +"\n";
//					Debug.Log ("Letter In Word - Sound is missing - '" + url + "'" + " Level: " + (lvl.levelId - 1) + " Segment Id: " + (segmentId + 1));
				}
			}
			break;
		case MonsterInputType.Word:
		case MonsterInputType.SoundWord:
			if (TryWord) {
				word = "";
				foreach (string letter in seg.MonsterRequiredLetters) {
					word += letter;
				}
//				fileName = ArabicBaseForm.Extract (RTL.Clean (word));
				fileName = RTL.Clean (word);
				if(words.ContainsKey(fileName)) {
					words.Remove(fileName);
				}
				url = "Sounds/Voice/Words/" + fileName;

				voice = Resources.Load (url) as AudioClip;
				if (voice == null) {
					logWord += "Word - Sound is missing - '" + /*RTL.Fix*/(url) + "'" + " File: level" + (lvl.levelId - 1) + ".xml Segment Id: " + (segmentId + 1) + "\n";
				}	
			}
			break;
		}
	}




}
