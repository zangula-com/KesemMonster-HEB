using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System;

[XmlRoot("Configurations")]
public class xAPIConfigurations {

	[XmlAttribute("documentId")]
	public string documentId;

	[XmlAttribute("documentName")]
	public string documentName;

	[XmlAttribute("instructorId")]
	public string instructorId;

	[XmlAttribute("instructorMailBox")]
	public string instructorMailBox;

	[XmlArray("Levels")]
	[XmlArrayItem("Level")]
	public xAPILevelTO[] _lvls;

	Dictionary<int, xAPILevelTO> _levels;

	public IEnumerator LoadFromResources(string path){
		TextAsset xmlDataFile = new TextAsset ();
		xmlDataFile = (TextAsset)Resources.Load (path, typeof(TextAsset));
		MemoryStream ms = new MemoryStream (xmlDataFile.bytes);

		XmlTextReader reader;
		yield return reader = new XmlTextReader  (ms);

		var serializer = new XmlSerializer(typeof(xAPIConfigurations));
		xAPIConfigurations xmlConfigurations = serializer.Deserialize(reader) as xAPIConfigurations;
	
//		Debug.Log (xmlConfigurations._levels.Length);
		xmlConfigurations.bind();
		xAPIController.Instance.configurations = xmlConfigurations;

		yield return true;
	}


	public void bind()
	{
		_levels = new Dictionary<int, xAPILevelTO> ();

		foreach (xAPILevelTO lvl in _lvls) {

			if (lvl != null && !_levels.ContainsKey (lvl.LevelId)) {
				_levels.Add (lvl.LevelId, lvl);
			}
		}
	}



	public string getIdForLevel(int index) {
		if (_levels.ContainsKey (index)) {
			return _levels[index].ItemId;
		} 
		return string.Empty;
	}


}
