using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETSchoolResponseTO : ICETData {

	public void Start() { }

	public CETSchoolTO[] value;
	public bool ok;
	public int code;
	public string description;



}
