using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class LevelButtonController : MonoBehaviour
{
    public Transform popupsHolder;

    public Image StarImage1;
    public Image StarImage2;
    public Image StarImage3;
    public Text LevelNumberText;
    public Image LockImage;



    public AudioClip VoiceTutorialClip;

    [Header("Collider Point")]
    public int ColliderPointId = -1;

    public MiniGameController.GameType ForceMiniGame = MiniGameController.GameType.None;

    protected bool isInited = false;
    protected int highestOpenLevelIndex;
    public int levelIndex;





    // Use this for initialization
    void Awake()
    {
        if (LevelNumberText != null)
        {
            LevelNumberText.transform.localScale /= 2;
            LevelNumberText.fontSize *= 2;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnEnable()
    {
        UpdateView();
    }

    void OnDisable()
    {
        if (levelIndex >= highestOpenLevelIndex && isInited == false)
        {
            stopAnimator();
        }
    }

    protected void Appear()
    {
        //		if (levelIndex >= highestOpenLevelIndex && isInited == false)
        {
            isInited = true;
            startAnimator();
            Invoke("stopAnimator", 0.5f);
        }
    }

    void stopAnimator()
    {
        GetComponent<Animator>().enabled = false;
    }

    void startAnimator()
    {
        GetComponent<Animator>().enabled = true;
    }

    public void UpdateView()
    {
        LoggerUtils.LogMessage("[LevelButtonController].UpdateView - 10");///

        highestOpenLevelIndex = UsersController.Instance.userData.getHighestOpenLevel();

        levelIndex = int.Parse(gameObject.name.Replace("Pin - Level ", ""));

        if (levelIndex >= highestOpenLevelIndex)
        {
            transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }

        int levelOpen = UsersController.Instance.userData.getHighestOpenLevel();

        if (levelOpen >= levelIndex)
        {
            Appear();
        }
        else
        {
            Invoke("Appear", .5f + (levelIndex - levelOpen) * .2f);
        }

        if (GameAssets.Instance.DEBUG_ACTIVE)
        {
            //	levelOpen = GameplayController.Instance.Levels.Length - 1;
            levelOpen = GameAssets.Instance.NumOfLevels - 1;
        }
        if (levelIndex <= levelOpen)
        {
            GetComponent<Button>().interactable = true;
            string levelNumber = (levelIndex + 1).ToString();

            Color fullColor = new Color(1, 1, 1, 1);
            //			Color emptyColor = new Color (0.0f, 0.0f, 0.0f, 0.7f);

            // Added by Tzahi
            int levelStars = UsersController.Instance.userData.getLevelStars(levelIndex);

            if (levelStars >= 1)
            {
                StarImage1.color = fullColor;
                StarImage1.gameObject.SetActive(true);
            }
            else
            {
                StarImage1.gameObject.SetActive(false);
            }

            if (levelStars >= 2)
            {
                StarImage3.color = fullColor;
                StarImage3.gameObject.SetActive(true);
            }
            else
            {
                StarImage3.gameObject.SetActive(false);
            }

            if (levelStars >= 3)
            {
                StarImage2.color = fullColor;
                StarImage2.gameObject.SetActive(true);
            }
            else
            {
                StarImage2.gameObject.SetActive(false);
            }

            LevelNumberText.text = levelNumber;

            LockImage.enabled = false;
            StarImage1.enabled = true;
            StarImage2.enabled = true;
            StarImage3.enabled = true;
            LevelNumberText.enabled = true;
            GetComponent<Button>().interactable = true;
        }
        else
        {
            GetComponent<Button>().interactable = false;

            LockImage.enabled = true;
            StarImage1.enabled = false;
            StarImage2.enabled = false;
            StarImage3.enabled = false;
            LevelNumberText.enabled = false;
        }
    }


    public void onClick()
    {
        //if (
        //    levelIndex < GameAssets.Instance.FreeLevels
        //    ||
        //    (UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId) && UsersController.Instance.IsPurchase == true)
        //    ||
        //    (!UsersController.Instance.UserId.Equals(SaveStatController.GuestUserId) && !string.IsNullOrEmpty(UsersController.Instance.UserId))
        //)
        //{

            if (levelIndex == 0)
            {
                int highestLevelOpenIndex = UsersController.Instance.userData.getHighestOpenLevel();
                if (highestLevelOpenIndex == 0)
                {
                    AudioController.Instance.PlaySound(VoiceTutorialClip);
                }
            }
            activateLevel();
        //}
        //else
        //{
        //    showMemberShipPopup();
        //}
    }

    public void setNotActive()
    {
        GetComponent<Button>().interactable = false;
    }


    void showMemberShipPopup()
    {

#if UNITY_WEBGL
		GameObject popup = Instantiate (Resources.Load ("Gameplay/Popups/PopupPanWebMemb") as GameObject, popupsHolder);
#else
        GameObject popup = Instantiate(Resources.Load("Gameplay/Popups/PopupPanMobileMem") as GameObject, popupsHolder);
#endif

        UIPopupMembership upm = popup.GetComponent<UIPopupMembership>();
        upm.init(false);
        upm.onSucsess = activateLevel;
    }

    void activateLevel()
    {
        GameAssets.CurrentLevelIndex = levelIndex;

        // Analytics 
        Dictionary<string, object> eData = new Dictionary<string, object>();
        eData["LevelNum"] = levelIndex;
        UAManager.SendCustomEvent(UACustomEventType.StartNewLvl, eData);


        if (ForceMiniGame == MiniGameController.GameType.None)
        {
            goToGame();
        }
        else
        {
            goToMiniGame();
        }
    }

    public void goToGame()
    {
        SceneController.Instance.LoadScene("GameScreen");
    }

    public void goToMiniGame()
    {
        GameAssets.Instance.ForceMiniGame = ForceMiniGame;
        GameAssets.Instance.MiniGameAsLevel = true;
        SceneController.Instance.LoadScene("MiniGamesScreen");

        UsersController.Instance.userData.setLastPlayingLevel(GameAssets.CurrentLevelIndex);
    }

}
