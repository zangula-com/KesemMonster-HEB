using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class MiniGameController : MonoBehaviour
{
	public static MiniGameController Instance;

	public BaseMiniGame MonsterPetting;
	public BaseMiniGame LetterTracing;
	public BaseMiniGame MemoryGame;

	public GameObject GrayOutBackground;

	public GameObject FeedbackGO;

	public Camera canvasCamera;

	BaseMiniGame currentGame;
	Monster _currentMonster; 
	int linkedToLevelId = -1;

	public BaseMiniGame CurrentGame
	{
		get { return currentGame; }
	}

	public enum GameType {
		None,
		CountTo10,
		MonsterPetting,
		LetterTracing,
		MemoryGame
	}


	void Awake()
	{
		Instance = this;
	}

	// Use this for initialization
	void Start () {
		hideAllGames ();

	}

	// Update is called once per frame
	void Update () {
	
	}

	public void hideAllGames()
	{
		if (GrayOutBackground != null) {
			GrayOutBackground.SetActive (false);
		}

		if(MonsterPetting != null) {MonsterPetting.gameObject.SetActive (false); }
		if(LetterTracing != null) {LetterTracing.gameObject.SetActive (false); }
		if(MemoryGame != null) {MemoryGame.gameObject.SetActive (false); }
	}

	public void StartRandomGame(Monster monster)
	{
		_currentMonster = monster;

		if (GameAssets.Instance.ForceMiniGame != GameType.None) {
			StartGame (GameAssets.Instance.ForceMiniGame);
			linkedToLevelId = GameAssets.CurrentLevelIndex;
			GameAssets.Instance.ForceMiniGame = GameType.None;
		} else {
			linkedToLevelId = -1;
			StartGame (_currentMonster.MiniGame);
		}
	}

	void StartGame(GameType game)
	{
		DestroyGame ();

		switch (game)
		{
		case GameType.MonsterPetting:
			currentGame = MonsterPetting;
			break;
		case GameType.LetterTracing:
			currentGame = LetterTracing;
			break;
		case GameType.MemoryGame:
			currentGame = MemoryGame;
			if (GrayOutBackground != null) {
				GrayOutBackground.SetActive (true);
			}
			break;
		}

		if (currentGame != null) {
			currentGame.gameObject.SetActive (true);
			currentGame.init (CurrentMonster);
			if (game == GameType.MonsterPetting) {
				TutorialController.Instance.StartTutorial (game);
			}
		} else {
			onMiniGameDone ();
		}
	}

	void DestroyGame()
	{
		if (GrayOutBackground != null) {
			GrayOutBackground.SetActive (false);
		}

		if (currentGame != null) {
			currentGame.gameObject.SetActive(false);
		}
		currentGame = null;
	}

	public void onMiniGameDone()
	{
		DestroyGame ();

		ResetEmotion ();

		UIMiniGame.Instance.ShowEndGamePanel();
		if (linkedToLevelId != -1) {
			UsersController.Instance.userData.setLevelStars (linkedToLevelId, 3);
			bool isNew  = UsersController.Instance.userData.setHighestOpenLevel (linkedToLevelId + 1);
			if (isNew) {
				int newItemId = DressingController.Instance.isNewItemAvailable (linkedToLevelId);
				if (newItemId > 0) {
					UsersController.Instance.userData.setNewAvailableAccessorie (newItemId);
				}
			}
			linkedToLevelId = -1;
		}
	}

	

	public void ResetEmotion()
	{
		if (CurrentMonster != null) {
			CurrentMonster.ResetEmotion ();
		}
	}


	public Monster CurrentMonster
	{
		get
		{
			return _currentMonster;
		}
	}

	public void LevelComplite()
	{

	}

	public Monster getNotEmotionMonster()
	{
		Monster[] monsters = UsersController.Instance.userData.getCollectedMonsters;

		foreach (Monster m in monsters) {
			if (m.EmotionType == MonsterEmotionTypes.Happy && m.IsReady) {
				return m;
			}
		}
		return null;
	}


}
