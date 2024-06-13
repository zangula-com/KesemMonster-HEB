using System;
using SimpleJSON;

public class xAPIEventHelper
{
	public static string getTimestamp() {
//									   2016-05-17T10:49:00+03:00
		return DateTime.Now.ToString ("yyyy-MM-ddTHH:mm:ss");
	}

	static string getUUID() {
		return  Guid.NewGuid().ToString();
	}

	static JSONObject createBaseJsonEvent() {
		JSONObject evt = null;

		if (UsersController.Instance && UsersController.Instance.UserTO != null && !string.IsNullOrEmpty (UsersController.Instance.UserTO.token)) {

			evt = new JSONObject ();
			evt ["timestamp"] = getTimestamp ();
			evt ["id"] = getUUID ();
			evt ["version"] = xAPIGlobal.xApiVersion;

			evt ["actor"]["objectType"] = "Agent";
			evt ["actor"]["name"] = UsersController.Instance.UserTO.displayName;
			evt ["actor"]["openid"] = xAPIGlobal.actor_openid_url + UsersController.Instance.UserTO.userID;

			evt ["object"]["objectType"] = xAPIGlobal.object_type_activity;

			evt ["context"]["registration"] = UsersController.Instance.UserTO.token;

			evt ["context"]["extensions"][xAPIGlobal.extension_openid_url + xAPIGlobal.extensions_ids_task_id] = "NONE";
			evt ["context"]["extensions"][xAPIGlobal.extension_openid_url + xAPIGlobal.extensions_ids_task_published] = xAPIEventHelper.getTimestamp();
			evt ["context"]["extensions"][xAPIGlobal.extension_openid_url + xAPIGlobal.extensions_ids_task_type] = "SelfLearning";//"NONE";
			evt ["context"]["extensions"][xAPIGlobal.extension_openid_url + xAPIGlobal.extensions_ids_task_group_id] = "NONE";
			evt ["context"]["extensions"][xAPIGlobal.extension_openid_url + xAPIGlobal.extensions_ids_task_school_id] = UsersController.Instance.UserTO.schoolID;

			JSONObject jo = new JSONObject ();
			jo ["objectType"] = xAPIGlobal.object_type_activity;
			jo ["id"] = "https://lo.testing.cet.ac.il/player/" + xAPIController.Instance.configurations.documentName;
			jo ["definition"] = new JSONObject ();
			jo ["definition"]["type"] = "https://id.tincanapi.com/activitytype/source";

			evt ["context"]["contextActivities"]["category"] = new JSONArray ();
			evt ["context"]["contextActivities"]["category"].Add (jo);

//			evt ["authority"]["objectType"] = "Agent";
//			evt ["authority"]["name"] =  GameAssets.Instance.xApi_instructorId;
//			evt ["authority"]["mbox"] = "mailto:" + GameAssets.Instance.xApi_instructorMailBox;
		}
		return evt;
	}

	static JSONArray getLangArray(string key, string val)
	{
		JSONArray ja = new JSONArray ();
		JSONObject jo = new JSONObject ();
		jo [key] = val;
		ja.Add (jo);
		return ja;
	}

	public static JSONObject createEnterToQuestionnaire() {
		JSONObject evt = createBaseJsonEvent();
		if (evt == null) {
			return null;
		}
		evt ["verb"]["id"] = xAPIGlobal.verb_openid_url + xAPIGlobal.verbs_ids_launched;
		evt ["verb"]["display"][xAPIGlobal.Culture] = xAPIGlobal.verbs_ids_launched;

		evt ["object"]["id"] = xAPIGlobal.ObjectId;
		evt ["object"]["definition"]["name"][xAPIGlobal.Culture] = xAPIController.Instance.configurations.documentName;
		evt ["object"]["definition"]["type"] = xAPIGlobal.object_format_openid_url + xAPIGlobal.objects_ids_lo;
		evt ["object"]["definition"]["extensions"] = new JSONObject ();

		evt ["context"]["instructor"]["mbox"] = "mailto:" + xAPIController.Instance.configurations.instructorMailBox;
		evt ["context"]["instructor"]["name"] = xAPIController.Instance.configurations.instructorId;

		return evt;
	}

	public static JSONObject createExitFromQuestionnaire(float score) {
		JSONObject evt = createBaseJsonEvent();
		if (evt == null) {
			return null;
		}

		evt ["verb"]["id"] = xAPIGlobal.verb_openid_url + xAPIGlobal.verbs_ids_exited;
		evt ["verb"]["display"][xAPIGlobal.Culture] = xAPIGlobal.verbs_ids_exited;

		evt ["object"]["id"] = xAPIGlobal.ObjectId;
		evt ["object"]["definition"]["name"][xAPIGlobal.Culture] = xAPIController.Instance.configurations.documentName;
		evt ["object"]["definition"]["type"] = xAPIGlobal.object_openid_url + xAPIGlobal.objects_ids_lo;
		evt ["object"]["definition"]["extensions"] = new JSONObject ();

		evt ["context"]["instructor"]["mbox"] = "mailto:" + xAPIController.Instance.configurations.instructorMailBox;
		evt ["context"]["instructor"]["name"] = xAPIController.Instance.configurations.instructorId;

		evt ["result"]["score"]["scaled"] = score / 100f;
		evt ["result"]["score"]["raw"] = (int)score;
		evt ["result"]["success"] = false;
		evt ["result"]["completion"] = false;

		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_full_answer ]["mainZone"] = "";
		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_score]["mainZone"] = 0;

		return evt;
	}

	public static JSONObject createEnterPage(int levelId, string pageId) {
		JSONObject evt = createBaseJsonEvent();
		if (evt == null) {
			return null;
		}

		evt ["verb"]["id"] = xAPIGlobal.verb_openid_url + xAPIGlobal.verbs_ids_launched;
		evt ["verb"]["display"][xAPIGlobal.Culture] = xAPIGlobal.verbs_ids_launched;

		evt ["object"]["id"] = xAPIGlobal.ObjectId + "#pageId=page_" + levelId;
		evt ["object"]["definition"]["name"][xAPIGlobal.Culture] = "page_" + levelId;
		evt ["object"]["definition"]["type"] = xAPIGlobal.object_openid_url + xAPIGlobal.objects_ids_page;

		return evt;
	}

	public static JSONObject createExitPage(int levelId, string pageId, float score, bool success, bool completed) {
		JSONObject evt = createBaseJsonEvent();
		if (evt == null) {
			return null;
		}
		evt ["verb"]["id"] = xAPIGlobal.verb_openid_url + xAPIGlobal.verbs_ids_exited;
		evt ["verb"]["display"][xAPIGlobal.Culture] = xAPIGlobal.verbs_ids_exited;

		evt ["object"]["id"] = xAPIGlobal.ObjectId + "#pageId=page_" + levelId;
		evt ["object"]["definition"]["name"][xAPIGlobal.Culture] = "page_" + levelId;
		evt ["object"]["definition"]["type"] = xAPIGlobal.object_openid_url + xAPIGlobal.objects_ids_page;

		evt ["result"]["score"]["scaled"] = score / 100f;
		evt ["result"]["score"]["raw"] = (int)score;
		evt ["result"]["success"] = success;
		evt ["result"]["completion"] = completed;

		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_full_answer ]["mainZone"] = "";
		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_score]["mainZone"] = 0;

		return evt;
	}

	public static JSONObject createSubmit(int levelId, string pageId, float score, bool success, bool completed) {
		JSONObject evt = createBaseJsonEvent();
		if (evt == null) {
			return null;
		}
		evt ["verb"]["id"] = xAPIGlobal.verb_openid_url + xAPIGlobal.verbs_ids_answered;
		evt ["verb"]["display"][xAPIGlobal.Culture] = xAPIGlobal.verbs_ids_answered;

		evt ["object"]["id"] = xAPIGlobal.ObjectId + "#pageId=page_" + levelId + "&questionId=question_" + pageId;

		evt ["object"]["definition"]["name"][xAPIGlobal.Culture] = xAPIController.Instance.configurations.documentName + " - Level_" + levelId;
		evt ["object"]["definition"]["type"] = xAPIGlobal.object_format_openid_url + xAPIGlobal.objects_format_ids_cmi_interaction + "." + xAPIGlobal.interaction_types_cloze;
		evt ["object"]["definition"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_types]["t1"] = "select";
		evt ["object"]["definition"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_graded]["t1"] = true;

		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_full_answer ]["t1"] = "7";
		evt ["result"]["extensions"][xAPIGlobal.object_openid_url + xAPIGlobal.extensions_ids_score]["t1"] = 1;
		evt ["result"]["response"] = "t1: 7";

		evt ["result"]["score"]["scaled"] = score / 100f;
		evt ["result"]["score"]["raw"] = (int)score;

		evt ["result"]["success"] = success;
		evt ["result"]["completion"] = completed;

		return evt;
	}
}
