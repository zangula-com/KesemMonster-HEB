using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;


public class CrateFeedbackAsset : MonoBehaviour {

	[MenuItem("GameObject/FTM/Create Feedback Asset")]
	static void CreateMemorycardCouple()
	{
		FeedbackAsset c = new FeedbackAsset  ();
		AssetDatabase.CreateAsset (c, "Assets/Prefabs/Feedback/Feedback.asset");
	}

}
