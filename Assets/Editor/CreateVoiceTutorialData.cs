using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class CreateVoiceTutorialData : MonoBehaviour {


	[MenuItem("GameObject/FTM/VoiceTutorial/Create Voice Tutorial Data")]
	static void CreateMemorycardCouple()
	{
		VoiceTutorialData c = new VoiceTutorialData ();
		AssetDatabase.CreateAsset (c, "Assets/Resources/Gameplay/Popups/VoiceTutorial/VoiceTutorialData.asset");
	}



}
