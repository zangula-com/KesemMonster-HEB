using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETSchoolTO {

	public string schoolID;
	public string schoolSign;
	public string name;
	public string closeDate;
	public string roleInSchool;
	public CETSchoolGroupTO[] userSchoolGroups;
	public int schoolCityId;
	public string schoolCityName;


/*
	"name": "בית-ספר נאור",
	"schoolID": "dd0964ef-aec7-4751-8aaf-4b8935c83670",
	"schoolSign": "141415",
	"schoolCityId": 67355,
	"schoolCityName": "תל אביב - יפו",
	"grade": [],
	"roleInSchool": "teacher"
*/


}
