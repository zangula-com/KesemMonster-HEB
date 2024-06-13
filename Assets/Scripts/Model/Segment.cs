using UnityEngine;
using System.Collections;
using System.Xml;
using System.Xml.Serialization;

[System.Serializable]
public class Segment {

	[XmlAttribute("VoiceTutorial")]
	public string VoiceTutorial;


	[XmlAttribute("spawnIds")]
	public string SpawnIds;

	[XmlAttribute("SegmentTime")]
	public float SegmentTime;

	[XmlArray("Stones")]
	[XmlArrayItem("string")]
	public Stone[] Stones;


	[XmlArray("MonsterRequiredLetters")]
	[XmlArrayItem("string")]
	public string[] MonsterRequiredLetters;

	[XmlArray("MonsterAllLetters")]
	[XmlArrayItem("string")]
	public string[] MonsterAllLetters;


	public void ShuffleStones() {
		System.Random rng = new System.Random ();

		int n = Stones.Length;
		while (n > 1) 
		{
			int k = rng.Next(n--);
			Stone temp = Stones[n];
			Stones[n] = Stones[k];
			Stones[k] = temp;
		}
	}

	public string valueForAnalitics
	{
		get {
			string s = string.Empty;

			switch (GameplayController.Instance.CurrentLevel.monsterInputType) {
			case MonsterInputType.Letter:
				s += "Letter: ";
				break;
			case MonsterInputType.LetterInWord:
				s += "Letter In Word: ";
				break;
			case MonsterInputType.Word:
				s += "Word: ";
				break;
			case MonsterInputType.SoundLetter:
				s += "Sound Letter: ";
				break;
			case MonsterInputType.SoundWord:
				s += "Sound Word: ";
				break;
			}


			for (int i = 0; i < MonsterRequiredLetters.Length; i++) {
				s += MonsterRequiredLetters [i];
			}
			return s;
		}

	}


}
