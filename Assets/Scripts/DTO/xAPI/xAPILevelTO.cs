using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System;

[System.Serializable]
public class xAPILevelTO {

	[XmlAttribute("LevelId")]
	public int LevelId	{ get; set; }

	[XmlAttribute("ItemId")]
	public string ItemId	{ get; set; }

}
