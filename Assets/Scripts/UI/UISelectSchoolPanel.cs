using System;
using System.Globalization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISelectSchoolPanel : MonoBehaviour {

	public Dropdown schoolsDdl;
	public Text schoolsDdlTemplateLabel;
	public Text schoolsDdlLabel;

	Action<CETUserTO> _callBack;
	CETUserTO _user;

	TextAnchor _initAnchor;
	TextAnchor _rtlAnchor;
	string _schoolId = string.Empty;


	void Awake () {
		_initAnchor = schoolsDdlTemplateLabel.alignment;
		_rtlAnchor = HebrewSupport.FixAlign (_initAnchor);
	}
/*
	void Start () {

	}
	
	void Update () {
		
	}
*/

	public  void init(Action<CETUserTO> callBack, CETUserTO user)
	{
		_callBack = callBack;
		_user = user;

		schoolsDdl.ClearOptions ();

		foreach(CETSchoolTO school in _user.schools ) {
			bool isRTL = HebrewSupport.IsHebrew (school.name);
			if (isRTL) {
				schoolsDdl.options.Add (new Dropdown.OptionData (HebrewSupport.Reverse (school.name)));	
				schoolsDdlTemplateLabel.alignment = _rtlAnchor;
			} else {
				schoolsDdl.options.Add (new Dropdown.OptionData (school.name));
				schoolsDdlTemplateLabel.alignment = _initAnchor;
			}
		}
		schoolsDdl.RefreshShownValue ();
		onChangeSelectedSchool ();
	}

	public void onChangeSelectedSchool()
	{
		if (schoolsDdlLabel != null) {
			bool isRTL = HebrewSupport.IsHebrew (schoolsDdlLabel.text);
			if (isRTL) {
				schoolsDdlLabel.alignment = _rtlAnchor;
			} else {
				schoolsDdlLabel.alignment = _initAnchor;
			}
		}
	}

	public void onSelectSchool()
	{
		_schoolId = _user.schools[schoolsDdl.value].schoolID;
		UsersController.Instance.dataConnector.setSchool (onResponse, "", "", _user, _schoolId);
	}

	void onResponse(CETUserTO user) {
		SaveStatController.Instance.SchoolId = _schoolId;
		_callBack (user);
		close ();
	}

	public void onCloseClick() {
		UsersController.Instance.dataConnector.setSchool (_callBack, "", "", _user, string.Empty);
		close ();
	}

	void close() {
		UIPopupPanel pop = gameObject.GetComponent<UIPopupPanel> ();
		if (pop != null) {
			pop.PopOut (true);
		} else {
			Destroy (gameObject);
		}
	}

}
