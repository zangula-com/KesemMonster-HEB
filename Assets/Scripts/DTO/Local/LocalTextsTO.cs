using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System;

[XmlRoot("Local")]
public class LocalTextsTO {


	[XmlArray("VoiceTutorial")]
	[XmlArrayItem("Text")]
	public VoiceTutorialTextTO[] _voiceTutorialTexts;


	public IEnumerator LoadFromResources(string path){
		TextAsset xmlDataFile = new TextAsset ();
		xmlDataFile = (TextAsset)Resources.Load (path, typeof(TextAsset));
		MemoryStream ms = new MemoryStream (xmlDataFile.bytes);

		XmlTextReader reader;
		yield return reader = new XmlTextReader  (ms);

		var serializer = new XmlSerializer(typeof(LocalTextsTO));
		LocalTextsTO xmlLocal = serializer.Deserialize(reader) as LocalTextsTO;

		xmlLocal.bind();

		yield return true;
	}



	public void bind()
	{
		Dictionary<string, Dictionary<string, VoiceTutorialTextTO>> voiceTutorials = new Dictionary<string, Dictionary<string, VoiceTutorialTextTO>> ();

		foreach (VoiceTutorialTextTO vt in _voiceTutorialTexts) {

			if (!voiceTutorials.ContainsKey (vt.Id)) {
				voiceTutorials.Add(vt.Id, new Dictionary<string, VoiceTutorialTextTO>());
			}

			if (voiceTutorials [vt.Id].ContainsKey (vt.Part)) {
				voiceTutorials [vt.Id] [vt.Part] = vt;
			} else {
				voiceTutorials [vt.Id].Add(vt.Part, vt);
			}
		}

		LocalController.Instance.voiceTutorials = voiceTutorials;


	}


}



