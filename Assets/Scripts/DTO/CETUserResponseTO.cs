using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETUserResponseTO : ICETData {

	public void Start() { }

//	public CETUserTO value;
	public CETLoginValueTO value;
	public bool ok;
	public int code;
	public string description;

}
/*
{
	"value":
	{
		"userAuthenticated":true,
		"pendingRequirements":
		{
			"updateEmail":false,
			"updatePassword":false,
			"pickSchool":false
		},
		"errorDescription":"",
		"user":
		{
			"userID":"6aed9ab6-5461-46fc-96cd-289cea2843eb",
			"token":"cf82247c-3107-42e0-86c8-4e5026504b77",
			"displayName":"רוני קנדל ",
			"userName":"043016740",
			"email":"",
			"avatarUrl":"",
			"userRole":"admin",
			"isSiteAdmin":false,
			"filterID":6449,
			"defaultRootFolder":6968,
			"schoolID":"00000000-0000-0000-0000-000000000000",
			"schoolName":"",
			"schoolSign":"",
			"grade":0,
			"schools":[]
		}
	},
	"ok":true,
	"code":0,
	"description":null
}
*/

