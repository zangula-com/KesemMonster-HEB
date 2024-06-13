using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkController : MonoBehaviour
{
    public static NetworkController Instance = null;

    public bool disableNetwork;
    public bool _isNetwork;
    float lastCheck = 0;


    public bool IsNetwork
    {
        get
        {
            return _isNetwork;
        }
        set
        {
            _isNetwork = value;
        }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SingletonLoader.CheckSingleton();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CheckNetwork(null);
    }

    void OnEnable()
    {

    }

    void Update()
    {
        lastCheck += Time.deltaTime;

        if (
            (IsNetwork == false && lastCheck >= GameAssets.Instance.checkNetworkTime)
            ||
            (IsNetwork == true && lastCheck >= GameAssets.Instance.checkNetworkTime * 10)
        )
        {
            lastCheck = 0f;
            CheckNetwork(null);
        }
    }



    public void init()
    {

    }


    public void CheckNetwork(Action<bool> callBack, string url = "", bool showErrorPopup = false)
    {
#if !UNITY_WEBGL
        StartCoroutine(TestNetwork(callBack, url, showErrorPopup));
#else
			IsNetwork = true;
			if (callBack != null) {
				callBack (true);
			}
#endif
    }

    IEnumerator TestNetwork(Action<bool> callBack, string url, bool showErrorPopup)
    {
        if (UsersController.Instance.isIDMLogin)
        {
            callBack(false);
            // TODO: Pop up - not logged out?
        }

        if (string.IsNullOrEmpty(url))
        {
            url = "https://www.google.com";
        }

        WWW www = new WWW(url);

        yield return www;

        if (www.error != null || (GameAssets.Instance.DEBUG_ACTIVE == true && disableNetwork == true))
        {
            IsNetwork = false;
            if (callBack != null)
            {
                callBack(false);
            }
            if (showErrorPopup == true)
            {
                ShowPopup();
            }
        }
        else
        {
            IsNetwork = true;
            if (callBack != null)
            {
                callBack(true);
            }
        }
    }

    void ShowPopup()
    {
        GameObject popupGO;
        GameObject go = GameObject.Find("Canvas");
        if (go != null)
        {
            popupGO = Instantiate(Resources.Load("Gameplay/Popups/PopupPanNoCon") as GameObject, go.transform);
        }
    }

}
