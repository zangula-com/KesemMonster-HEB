using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameAssets : MonoBehaviour {
	const string URL_API_User  			= "https://ebag${Environment}.cet.ac.il/api/users/";
	const string URL_API_Subscription	= "https://ebag${Environment}.cet.ac.il/api/subscription/userhasmonsters";
	const string URL_API_IDM_Subscription	= "https://ebag${Environment}.cet.ac.il/api/subscription/userHasProduct?productId=";


	const string URL_API_LoadState		= "https://feedthemonster.testing.cet.ac.il/State.asmx/GetDocument";
	const string URL_API_SaveState		= "https://feedthemonster.testing.cet.ac.il/State.asmx/SaveDocument";
	const string URL_xAPIStates			= "https://adaptiverouter${Environment}.cet.ac.il/api/AdaptiveRouter";

	   const string URL_IDMService_login = "https://ebag.cet.ac.il/KesemMonster/App/start.html";
//	const string URL_IDMService_login = "https://lgn.edu.gov.il/nidp/wsfed/ep?id=EduCombinedAuthUidPwd&sid=0&option=credential&sid=0";
	const string URL_IDMService_logout = "https://ebag.cet.ac.il/KesemMonster/App/logout.html";
    public const string URL_IDMreturnURLSuccess = "https://ebag.cet.ac.il/KesemMonster/App/end.html";
    
    const string URL_IDMService_test	= "https://mok.cet.ac.il/idm/idm_ftm.html";



	public static string URL_User {
		get {
			string url_user = GameAssets.Instance.ReplaceEnvironment(URL_API_User);

			LoggerUtils.LogMessage("[GameAssets].URL_User - 10 - " +url_user);//////////
			return url_user;
		}
	} 

	public static string URL_Subscription {
		get {
            //Debug.Log("isIDMLogin:" + UsersController.Instance.isIDMLogin);

            //if(UsersController.Instance.isIDMLogin)
            //{
            //    string url = GameAssets.Instance.ReplaceEnvironment(URL_API_IDM_Subscription);
            //    return url + GameAssets.Instance.crm_productId;
            //}
            //else
            {
                string url = GameAssets.Instance.ReplaceEnvironment(URL_API_Subscription);
                return url;
            }
        }
	} 


	public static string URL_LoadState {
		get { return GameAssets.Instance.ReplaceEnvironment(URL_API_LoadState); }
	} 

	public static string URL_SaveState {
		get { return GameAssets.Instance.ReplaceEnvironment(URL_API_SaveState); }
	} 

	public static string URL_xAPI {
		get { return GameAssets.Instance.ReplaceEnvironment(URL_xAPIStates); }
	}

    public static string URL_IDM
    {
        get
        {
            if (GameAssets.Instance.AppEnvironment == Environment.testing)
            {
                return GameAssets.Instance.ReplaceEnvironment(URL_IDMService_test);
            }
            return GameAssets.Instance.ReplaceEnvironment(URL_IDMService_login);
        }
    }
    
    public static string URL_IDM_LOGOUT
    {
        get
        {
            return GameAssets.Instance.ReplaceEnvironment(URL_IDMService_logout);
        }
    }

    public enum Environment {
		testing = 0,
		prod = 1,
		dev = 2,
	}

	public static GameAssets Instance;


	public static int CurrentLevelIndex = 0;
	public static int NextLevelIndex = -1;

	public Environment AppEnvironment;

	public GameObject tutorialHend;

	public string Purchase_AllGame = "com.cet.monsterofkesem.openallgame";
	public string AppId = "Kesem";

	public int NumOfLevels = 76;
	public int FreeLevels = 7;

    public int keepLoginSessionDays = 0;// 30;

	public float checkNetworkTime = 10f;


//	public Sprite[] ProfileSprites;
	public AudioClip ClickSound;

	public Level DefaultLevelTempletes;


	[Header("WebGL Vantage ")]
	public float WebGLExtraTimeSegment = 0.4f;


	[Header("Timers")]
	[Range(0f, 300f)]
	public float TimerSeconds_Save = 10f;
	[Range(0f, 300f)]
	public float TimerSeconds_Refresh = 60f;



	[Header("CRM")]
	public string crm_productId;


	[Header("Amazone s3")]
	public string s3_bucketName;
	public string s3_bucketRegion;
	public string s3_IdentityPoolId;

	public int s3_RetryLoadData = 4;


	[Header("xApi")]
	public bool xApi_active;

	[Header("Debug")]
	public bool DEBUG_ACTIVE;
	public bool DEBUG_SKIP_SUBSCRIPTION;
	public bool DEBUG_LOG_ACTIVE;





	[HideInInspector]
	public Monster NewMonster = null;

	[HideInInspector]
	public string NextScene = string.Empty;
	
	[HideInInspector]
	public MiniGameController.GameType ForceMiniGame =  MiniGameController.GameType.None;

	[HideInInspector]
	public bool MiniGameAsLevel = false;
	
	[HideInInspector]
	public MonsterType ForceMonster = MonsterType.NONE;

	[HideInInspector]
	public MonsterType DefaultMonster = MonsterType.NONE;

	[HideInInspector]
	public bool AutoStartMiniGame = false;

	void Awake () {
	//	PlayerPrefs.DeleteAll();
	//	Caching.ClearCache();
		LoggerUtils.LogMessage("try...");

		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad (gameObject);
			SingletonLoader.CheckSingleton();
		} else if (Instance != this) {
			Destroy (gameObject);
		}
	}





	public void init()
	{
		if (!DEBUG_ACTIVE) {
			this.AppEnvironment = Environment.prod;
		}
	}


	#if UNITY_EDITOR
	int fr = 0;
	bool isScreenshot = false;
	void Update () {

		if (GameAssets.Instance.DEBUG_ACTIVE == true) {
			if (Input.GetKeyDown (KeyCode.P)) {
				isScreenshot = !isScreenshot;
			}
			if (isScreenshot == true) {
				ScreenCapture.CaptureScreenshot("Screenshots\\Screenshot_" + fr.ToString() + ".png");
				fr++;
			}
		}
    }
	#endif

	public string ReplaceEnvironment(string url) {
		if (AppEnvironment != Environment.prod) {
			return url.Replace ("${Environment}", "." + AppEnvironment.ToString());
		} else {
			return url.Replace ("${Environment}", "");
		}
	}

}
