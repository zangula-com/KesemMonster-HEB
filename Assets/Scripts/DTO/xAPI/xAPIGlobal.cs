using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class xAPIGlobal
{
	public const string Culture = "en-US";

	public const string xApiVersion		= "1.0.1";

	public const string actor_openid_url = "https://sso.cet.ac.il/";

	public const string verb_openid_url = "https://adlnet.gov/expapi/verbs/";
	public const string verbs_ids_answered= "answered";
	public const string verbs_ids_asked = "asked";
	public const string verbs_ids_asked_check = "asked_check";
	public const string verbs_ids_asked_showAnswer = "asked_show_answer";
	public const string verbs_ids_asked_showHint = "asked_showHint";
	public const string verbs_ids_attempted = "attempted";
	public const string verbs_ids_attended = "attended";
	public const string verbs_ids_commented = "commented";
	public const string verbs_ids_completed ="completed";
	public const string verbs_ids_exited = "exited";
	public const string verbs_ids_experienced = "experienced";
	public const string verbs_ids_failed = "failed";
	public const string verbs_ids_imported = "imported";
	public const string verbs_ids_initialized = "initialized";
	public const string verbs_ids_interacted = "interacted";
	public const string verbs_ids_launched = "launched";
	public const string verbs_ids_mastered = "mastered";
	public const string verbs_ids_passed = "passed";
	public const string verbs_ids_preferred = "preferred";
	public const string verbs_ids_progressed = "progressed";
	public const string verbs_ids_registered = "registered";
	public const string verbs_ids_responded = "responded";
	public const string verbs_ids_resumed = "resumed";
	public const string verbs_ids_scored = "scored";
	public const string verbs_ids_shared = "shared";
	public const string verbs_ids_suspended = "suspended";
	public const string verbs_ids_terminated = "terminated";
	public const string verbs_ids_voided = "voided";
	public const string verbs_ids_cleared = "cleared";
	public const string verbs_ids_login = "logged-in";
	public const string verbs_ids_logout = "logged-out";
	public const string verbs_ids_submited = "submitted";
	public const string verbs_ids_show_grade = "show_grade";
	public const string verbs_ids_additional_exercise = "additional_exercise";
	public const string verbs_ids_asked_notUnderstandable = "didnt_understand";
	public const string verbs_ids_asked_Understandable = "understand";
	public const string verbs_ids_asked_showAlternativeRepresentation = "asked_assistance_alternative";
	public const string verbs_ids_asked_showExample = "asked_showExample";
	public const string verbs_ids_asked_open_assistance = "asked_open_assistance";
	public const string verbs_ids_experienced_played = "experienced_played";
	public const string verbs_ids_experienced_stopped = "experienced_stopped";
	public const string verbs_ids_experienced_paused = "experienced_paused";
	public const string verbs_ids_experienced_extended = "experienced_extended";
	public const string verbs_ids_experienced_decreased = "experienced_decreased";
	public const string verbs_ids_experienced_seek = "experienced_seek";
	public const string verbs_ids_none = "NONE";

	public const string verb_media_openid_url = "https://xapi.cet.ac.il/verbs/";
	public const string verbs_media_ids_paused = "paused";
	public const string verbs_media_ids_stopped = "stopped";
	public const string verbs_media_ids_full_screen = "full_screen";


	public const string object_id = "https://lo${Environment}.cet.ac.il/player/?document=${DocumentId}&language=he";

	public const string object_openid_url = "https://xapi.cet.ac.il/";
	public const string objects_ids_course = "course";
	public const string objects_ids_lo = "lo";
	public const string objects_ids_page = "page";


	public const string object_format_openid_url = "https://adlnet.gov/expapi/activities/";
	public const string object_type_activity = "Activity";
	public const string objects_format_ids_cmi_interaction = "cmi.interaction";
	public const string objects_format_ids_cmi_interaction_lines = "cmi.interaction.lines";
	public const string objects_format_ids_cmi_interaction_ranging = "cmi.interaction.ranging";
	public const string objects_format_ids_cmi_interaction_matching_groups = "cmi.interaction.matching_groups";
	public const string objects_format_ids_cmi_interaction_combined = "cmi.interaction.combined";
	public const string objects_format_ids_cmi_interaction_choice = "cmi.interaction.choice";
	public const string objects_format_ids_cmi_interaction_fill_in = "cmi.interaction.fill-in";
	public const string objects_format_ids_cmi_interaction_matching = "cmi.interaction.matching";
	public const string objects_format_ids_cmi_interaction_embbed_diagram = "cmi.interaction.embbed.diagram";
	public const string objects_format_ids_cmi_interaction_embbed_fraction = "cmi.interaction.embbed.fraction";
	public const string objects_format_ids_cmi_interaction_embbed = "cmi.interaction.embbed";
	public const string objects_format_ids_media = "media";
	public const string objects_format_ids_link = "link";
	public const string objects_format_ids_lo = "lo";
	public const string objects_format_ids_page = "page";

	public const string extension_openid_url = "https://xapi.cet.ac.il/";
	public const string extensions_ids_ip = "ip";
	public const string extensions_ids_device = "device";
	public const string extensions_ids_task_id = "task_id";
	public const string extensions_ids_task_published = "task_published";
	public const string extensions_ids_task_type = "task_type";
	public const string extensions_ids_task_group_id = "task_group_id";
	public const string extensions_ids_task_school_id = "task_school_id";
	public const string extensions_ids_task_client_user_agent= "client_user_agent";
	public const string extensions_ids_task_client_ip = "client_ip";


	public const string extensions_ids_full_answer = "full_answer";
	public const string extensions_ids_score = "score";
	public const string extensions_ids_types = "types";
	public const string extensions_ids_graded = "graded";
	public const string extensions_ids_link = "link";
	public const string extensions_ids_current_time = "current_time";

	public const string task_types_grade = "grade";
	public const string task_types_nograde = "nograde";
	public const string task_types_exam = "exam";

	public const string interaction_types_choice = "choice";
	public const string interaction_types_fill_in = "fill-in";
	public const string interaction_types_free_text = "free-text";
	public const string interaction_types_matching = "matching";
	public const string interaction_types_dot2dot = "dot2dot";
	public const string interaction_types_dragndrop = "dragndrop";
	public const string interaction_types_range = "range";
	public const string interaction_types_text_it = "TextIT";
	public const string interaction_types_combined = "combined";
	public const string interaction_types_cloze = "cloze";
	public const string interaction_types_hotspot = "hotspot";
	public const string interaction_types_link = "link";
	public const string interaction_types_order = "order";
	public const string interaction_types_unseen = "unseen";
	public const string interaction_types_grid = "grid";

	public const string actor = "\"actor\":{ \"objectType\":\"Agent\"}";




	public static string ObjectId
	{
		get{
			string id;
			id = GameAssets.Instance.ReplaceEnvironment (xAPIGlobal.object_id).Replace ("${DocumentId}", xAPIController.Instance.configurations.documentId);

//			id = GameAssets.Instance.ReplaceEnvironment (xAPIGlobal.object_id).Replace ("${DocumentId}", (GameAssets.Instance.AppEnvironment == GameAssets.Environment.testing) ?  GameAssets.Instance.xApi_t_documentId: GameAssets.Instance.xApi_p_documentId);
			return id;	
		}
	}



}
