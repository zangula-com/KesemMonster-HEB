using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class SingletonLoader : MonoBehaviour
{
    //	public static SingletonLoader Instance = null;

#if UNITY_WEBGL && !UNITY_EDITOR
	[DllImport("__Internal")]
	public static extern bool WebGL_isSiteAllow();
#endif

    // Unity functionality --------------------------------------------------------

    void Awake()
    {
        //		PlayerPrefs.DeleteAll ();

        LoggerUtils.LogMessage("[SingletonLoader].Awake - 10");//////////

#if UNITY_WEBGL && !UNITY_EDITOR
		if(!WebGL_isSiteAllow()) {
			UnityEngine.SceneManagement.SceneManager.LoadScene("SiteError");
			return;
		}
#endif

        Application.runInBackground = false;

        Input.multiTouchEnabled = false;

        if (LogConntroller.Instance == null)
        {
            gameObject.AddComponent<LogConntroller>();
        }

        if (NetworkController.Instance == null)
        {
            gameObject.AddComponent<NetworkController>();
        }
        if (SaveStatController.Instance == null)
        {
            gameObject.AddComponent<SaveStatController>();
        }
        if (Timer.Instance == null)
        {
            gameObject.AddComponent<Timer>();
        }
        if (Analitics.Instance == null)
        {
            gameObject.AddComponent<Analitics>();
        }
        if (AppsFlyerController.Instance == null)
        {
            gameObject.AddComponent<AppsFlyerController>();
        }
        if (AudioController.Instance == null)
        {
            gameObject.AddComponent<AudioController>();
        }
        if (UsersController.Instance == null)
        {
            gameObject.AddComponent<UsersController>();
        }
        if (DressingController.Instance == null)
        {
            gameObject.AddComponent<DressingController>();
        }
        if (XMLController.Instance == null)
        {
            gameObject.AddComponent<XMLController>();
        }
        if (TutorialController.Instance == null)
        {
            gameObject.AddComponent<TutorialController>();
        }
        if (CETDataController.Instance == null)
        {
            gameObject.AddComponent<CETDataController>();
        }
        if (xAPIController.Instance == null)
        {
            gameObject.AddComponent<xAPIController>();
        }
        if (LocalController.Instance == null)
        {
            gameObject.AddComponent<LocalController>();
        }

#if !UNITY_WEBGL
        if (InAppConnector.Instance == null)
        {
            gameObject.AddComponent<InAppConnector>();
        }
#endif

        if (SceneController.Instance == null)
        {
            loadSceneController();
        }

        Destroy(this);
    }


    public static void CheckSingleton()
    {

        if (
            LogConntroller.Instance != null
            &&
            NetworkController.Instance != null
            &&
            GameAssets.Instance != null
            &&
            Timer.Instance != null
            &&
            Analitics.Instance != null
            &&
            AppsFlyerController.Instance != null
            &&
            AudioController.Instance != null
            &&
            UsersController.Instance != null
            &&
            DressingController.Instance != null
            &&
            SaveStatController.Instance != null
            &&
            xAPIController.Instance != null
            &&
            LocalController.Instance != null
            &&
            XMLController.Instance != null
            &&
            TutorialController.Instance != null
            &&
            CETDataController.Instance != null
#if !UNITY_WEBGL
            &&
            InAppConnector.Instance != null
#endif
        )
        {
            LogConntroller.Instance.init();
            NetworkController.Instance.init();
            GameAssets.Instance.init();
            Timer.Instance.init();
            Analitics.Instance.init();

            // AppsFlyerController.Instance.init();


            SaveStatController.Instance.init();
            AudioController.Instance.init();
            UsersController.Instance.init();
            DressingController.Instance.init();
            xAPIController.Instance.init();
            LocalController.Instance.init();
            XMLController.Instance.init();
            TutorialController.Instance.init();
            CETDataController.Instance.init();
#if !UNITY_WEBGL
            InAppConnector.Instance.init();
#endif
            //			Destroy (Instance.gameObject);
            //			Destroy (Instance);

        }
    }

    void loadSceneController()
    {

        // LoggerUtils.LogMessage("[SingletonLoader].loadSceneController - 10 ");

        // ShefygUtils.Instance.LoadResourceAsGameObj("Gameplay/SceneController", handleAssetLoaded);

        if (SceneController.Instance == null)
        {
            GameObject goLoader = Instantiate(Resources.Load("Gameplay/SceneController") as GameObject);
        }


    }

    private void handleAssetLoaded(string assPath, bool status = false, GameObject go = null)
    {
        if (status)
        {
            LoggerUtils.LogMessage("[SingletonLoader].handleAssetLoaded - 10 Got " + assPath);
        }
    }


}
