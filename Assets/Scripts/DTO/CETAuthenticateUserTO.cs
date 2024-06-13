using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CETAuthenticateUserTO {
	//{username: "עומרמורה", password: "123456", originURL: "ebag.testing.cet.ac.il"}

	public string username;
	public string password;
	public string originURL;


	public static CETAuthenticateUserTO create(string username, string password, string originURL) {
		CETAuthenticateUserTO to = new CETAuthenticateUserTO ();
		to.username = username;
		to.password = password;
		to.originURL = originURL;
		return to;
	}

}
