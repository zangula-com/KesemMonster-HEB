using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance;

    public GameObject MainObject;

    public string SceneToLoad = "GameScreen";

    Animator anim;
    bool isReady = true;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(MainObject);
            SingletonLoader.CheckSingleton();

            anim = GetComponent<Animator>();
            anim.SetBool("IsActive", false);
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    /*
        void Start () {

        }

        void Update () {

        }
    */

    public void init()
    {
        anim.SetBool("IsActive", false);
        isReady = true;
    }

    public void LoadScene(string sceneName)
    {
        if (!string.IsNullOrEmpty(sceneName) && isReady == true)
        {
            isReady = false;
            this.SceneToLoad = sceneName;
            anim.SetBool("IsActive", true);
        }
    }

    public void onReadyToLoad()
    {
        DestroyNotNececeryObjects();
        CreateSceneLoader();
    }

    public void onReadyToHide()
    {
        anim.SetBool("IsActive", false);
        Invoke("setReady", 0.5f);
    }

    void setReady()
    {
        isReady = true;
    }

    void DestroyNotNececeryObjects()
    {
        Destroy(GameObject.Find("Canvas"));
        Destroy(GameObject.Find("Mini Game Canvas"));
        Destroy(GameObject.Find("MonsterBar"));
        Destroy(GameObject.Find("Gameplay"));
        Destroy(GameObject.Find("Background"));
    }

    void CreateSceneLoader()
    {
        GameObject go = new GameObject("SceneLoader");
        SceneLoader sceneLoader = go.AddComponent<SceneLoader>();

        //		sceneLoader.minimumTime = 0;
        sceneLoader.scene = SceneToLoad;
        sceneLoader.isActive = true;
    }



    public void ShowLoginPopup(Action<CETUserTO> callBack, CETUserTO user)
    {
        GameObject go = GameObject.Find("Canvas");

        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanSelectScholl") as GameObject, (go != null) ? go.transform : null);

        UISelectSchoolPanel ussp = popup.GetComponent<UISelectSchoolPanel>();
        ussp.init(callBack, user);

    }


}
