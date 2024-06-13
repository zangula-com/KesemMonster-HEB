using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETLoginValueTO {

	public bool userAuthenticated;
	public string errorDescription;

	public CETPendingRequirementsTO pendingRequirements;
	public CETUserTO user;
}
