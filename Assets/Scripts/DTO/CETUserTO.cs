using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETUserTO {

	public string userID;
	public string token;
	public string displayName;
	public string userName;
	public string email;
	public string avatarUrl;
	public string userRole;
	public int filterID;
	public int defaultRootFolder;
	public string schoolID;
	public string schoolName;
	public string schoolSign;
	public int grade;

	public bool isSiteAdmin;
	public CETSchoolTO[] schools;


}
/*
{
	"userID":"6aed9ab6-5461-46fc-96cd-289cea2843eb",
	"token":"0cf9f174-8dbf-4872-a0b7-c030ddf14585",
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
*/