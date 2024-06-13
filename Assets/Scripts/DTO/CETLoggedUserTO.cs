using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETLoggedUserTO
{
	public bool userAuthenticated;
	public CETUserTO userLogged;
    public AuthReq authenticationPendingRequirements;
    public string displayName;
    public string errorDescription;
    public int errorCode;

    [Serializable]
    public class AuthReq
    {
        public bool updatePassword;
        public bool updateEmail;
        public bool pickSchool;
    }
}

/*
{
    {"userAuthenticated":true,
    "userLogged":{"userID":"ef005675-c174-47e7-b032-582a38157bfe","token":"acad9942-5128-4599-8026-8e6d4756432d","firstName":"מורה","lastName":"דורון","displayName":"מורה דורון","gender":"male","userName":"מורהדורון","email":"doronb@cet.ac.il","avatarUrl":"http://mybag.ebag.cet.ac.il/Common/UserForms/PersonalDetails/GetAvatarImage.ashx?gAvatarID=920bf791-fd18-4d01-b8c0-ba1a550878b8","userRole":"guest","actualUserRole":null,"isSiteAdmin":false,"filterID":0,"defaultRootFolder":6968,"schoolID":"00000000-0000-0000-0000-000000000000","schoolName":null,"schoolSign":null,"grade":0,"schools":[{"name":"בית-ספר יסודי","schoolID":"008dd1bf-1f8a-44d4-bd83-8e06e45a4180","schoolSign":"123123","schoolCityId":67355,"schoolCityName":"תל אביב - יפו","grade":[],"roleInSchool":"teacher"},{"name":"בדיקות QA","schoolID":"cb5ebba5-9337-47a7-a549-b672f8477f1e","schoolSign":"666666","schoolCityId":67355,"schoolCityName":"תל אביב - יפו","grade":[12],"roleInSchool":"student"}]},
    "authenticationPendingRequirements":{"updatePassword":false,"updateEmail":false,"pickSchool":true},
    "displayName":"מורה דורון",
    "errorDescription":"",
    "errorCode":0}
}
*/
