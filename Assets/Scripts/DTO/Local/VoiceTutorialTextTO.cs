using System;
using System.Xml;
using System.Xml.Serialization;


[System.Serializable]
public class VoiceTutorialTextTO
{

	[XmlAttribute("Id")]
	public string Id	{ get; set; }

	[XmlAttribute("Part")]
	public string Part	{ get; set; }

	[XmlText()]
	public string Content { get; set; }

}

