using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveState {

	void init ();

	void getUserData (Action<string> callBack, string callBackGameObject, string callBackFunction, string fileName);
	void setUserData (Action<bool> callBack, string callBackGameObject, string callBackFunction, string fileName, string content);

}
