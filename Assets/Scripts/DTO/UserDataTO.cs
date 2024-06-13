using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UserDataTO
{
	public string UserId;
	public int HighestOpenLevel;
	public int LastPlayingLevel;
	public int LastLetterGroup;
	public int LastMonsterIndex;
	public int LastPettingZoneTutorial;
	public int BonusPuzzleTutorialCount;

	public bool HasReadyMonster;
	public int MiniGameTutorialCount;
	public int NewAvailableAccessorie;
	
	public UserLevelTO[] Levels;
	public UserMonsterTO[] Monsters;



	Dictionary<int, UserLevelTO> mLevels = null;
	Dictionary<MonsterType, UserMonsterTO> mMonsters = null;

//	public bool isChanged { get; set; }

	public void MarkToSave() {
		UsersController.Instance.save (this);
	}

	public int getHighestOpenLevel() {
		if (HighestOpenLevel < 0) {
			HighestOpenLevel = 0;
		}
		return HighestOpenLevel;
	}
	public bool setHighestOpenLevel(int levelId) {
		if (levelId > HighestOpenLevel) {
			HighestOpenLevel = levelId;
			MarkToSave ();
			return true;
		}
		return false;
	}

	public int getLastPlayingLevel() {
		if (LastPlayingLevel < 0) {
			LastPlayingLevel = 0;
		}
		return LastPlayingLevel;
	}
	public void setLastPlayingLevel(int levelId) {
		if (LastPlayingLevel != levelId) {
			LastPlayingLevel = levelId;
			MarkToSave ();
		}
	}

	public int getLastLetterGroup () {
		return LastLetterGroup;
	}
	public void setLastLetterGroup (int letterGroup) {
		int newLetterGroup = Mathf.Max (LastLetterGroup, letterGroup);
		if(newLetterGroup > LastLetterGroup) {
			LastLetterGroup = newLetterGroup;
			MarkToSave ();
		}
	}

	public int getLastMonsterIndex () {
		return LastMonsterIndex;
	}
	public void setLastMonsterIndex (int monsterIndex) {
		if (LastMonsterIndex != monsterIndex) {
			LastMonsterIndex = monsterIndex;
			MarkToSave ();
		}
	}

	public int getLastPettingZoneTutorial () {
		return LastPettingZoneTutorial;
	}
	public void setLastPettingZoneTutorial (int lastPettingZoneTutorial) {
		if (LastPettingZoneTutorial != lastPettingZoneTutorial) {
			LastPettingZoneTutorial = lastPettingZoneTutorial;
			MarkToSave ();
		}
	}

	public int getBonusPuzzleTutorialCount () {
		return BonusPuzzleTutorialCount;
	}
	public void addToBonusPuzzleTutorialCount () {
		BonusPuzzleTutorialCount++;
		MarkToSave ();
	}

	public bool getHasReadyMonster () {
		return HasReadyMonster;
	}
	public void setReadyMonster () {
		if (!HasReadyMonster) {
			HasReadyMonster = true;
			MarkToSave ();
		}
	}

	public int getMiniGameTutorialCount () {
		return MiniGameTutorialCount;
	}

	public void addToMiniGameTutorialCount () {
		MiniGameTutorialCount++;
		MarkToSave ();
	}

	#region Levels
		public void OrganizeLevel() {
			if (mLevels == null) {
				mLevels = new Dictionary<int, UserLevelTO> ();
				if (Levels != null) {
					foreach (UserLevelTO l in Levels) {
						if (l != null && !mLevels.ContainsKey(l.id)) {
							mLevels.Add (l.id, l);
						}
					}
				} else {
					Levels = new UserLevelTO[0];
				}
			}
		}
		void updateLevelArray() {
			List<UserLevelTO> l = new List<UserLevelTO> (mLevels.Values);
			Levels = l.ToArray ();
		}

		UserLevelTO getLevel(int levelId) {
			UserLevelTO level = null;
			if (mLevels != null) {
				if (!mLevels.ContainsKey (levelId)) {
					mLevels.Add (levelId, UserLevelTO.create (levelId, 0, 0, 0));	
				}
				level = mLevels [levelId];
			}
			return level;
		}


	public void setLevelStars (int levelId, int stars) {
		UserLevelTO level = getLevel(levelId);
		
		int max = Mathf.Max (level.stars, stars);
		if(level.stars < max) {
			level.stars = max;	
			MarkToSave ();
		}
	}
	public int getLevelStars(int levelId) {
		UserLevelTO level = getLevel(levelId);
		return level.stars;
	}

	public int getLevelScore(int levelId) {
		UserLevelTO level = getLevel(levelId);
		return level.score;
	}
	public void setLevelScore (int levelId, int score) {
		UserLevelTO level = getLevel(levelId);
		int max = Mathf.Max (level.score, score);
		if (level.score < max) {
			level.score = max;
		MarkToSave ();
		}
	}

	 
	public bool setLevelSucsessScore (int levelId, int score) {
		UserLevelTO level = getLevel(levelId);
		int max = Mathf.Max (level.sucsessScore, score);
		if (level.sucsessScore < max) {
			level.sucsessScore = max;
			MarkToSave ();
			return true;
		}
		return false;
	}


	#endregion

	#region Monsters
		public void OrganizeMonsters()
		{
			if (mMonsters == null) {
				mMonsters = new Dictionary<MonsterType, UserMonsterTO> ();
				if (Monsters != null) {
					foreach (UserMonsterTO m in Monsters) {
					if (m != null && m.type != MonsterType.NONE) {
							mMonsters.Add (m.type, m);
						}
					}
				} else {
					Monsters = new UserMonsterTO[0];
				}
			}
		}

		void updateMonsterArray() {
			List<UserMonsterTO> m = new List<UserMonsterTO> (mMonsters.Values);
			Monsters = m.ToArray ();
		}

		UserMonsterTO getMonster(MonsterType monsterType) {
			UserMonsterTO monster = null;

			if (mMonsters != null && mMonsters.ContainsKey (monsterType)) {
				monster = mMonsters [monsterType];
			}
			return monster;
		}

		public int CollectionLength {
			get {
				int num = 0;

				if (mMonsters != null) {
					num = mMonsters.Count;
				}
				return num;
			}
		}

		public int setMonsterLevelFaled(Monster monster) {
			int num = getMonsterLevelFaled (monster) + 1;
			setMonsterLevelFaled (monster, num);
			return num;
		}
		public void setMonsterLevelFaled(Monster monster, int num) {
			if (monster.MiniGame == MiniGameController.GameType.None) {
				return;
			}
			UserMonsterTO userMonster = getMonster(monster.MonsterType); 
			userMonster.levelFaled = num;
		MarkToSave ();
		}
		public int getMonsterLevelFaled(Monster monster) {
			UserMonsterTO userMonster = getMonster(monster.MonsterType); 
			return userMonster.levelFaled;
		}

		public int setMonsterLastUsed(Monster monster) {
			UserMonsterTO userMonster = getMonster(monster.MonsterType); 
			userMonster.monsterLastUsed = DateTime.Now;
		MarkToSave ();

			return getMonsterLastUsed (monster.MonsterType);
		}

		public int getMonsterLastUsed(MonsterType monsterType) {
			UserMonsterTO userMonster = getMonster(monsterType); 
			DateTime now = DateTime.Now.Date;
			return (int)((now - userMonster.monsterLastUsed).TotalDays);
		}

		public MonsterEmotionTypes getMonsterEmotionType (Monster monster)
		{
			UserMonsterTO userMonster = getMonster(monster.MonsterType); 
			return userMonster.emotionType;
		}
		public void setMonsterEmotionType (Monster monster, MonsterEmotionTypes emotionType)
		{
			if (emotionType == MonsterEmotionTypes.NONE) {
				return;
			}
			UserMonsterTO userMonster = getMonster(monster.MonsterType); 
			userMonster.emotionType = emotionType;
		MarkToSave ();
		}

		public void addFirstFriendsToCollection() {
			addFriendToCollection (MonsterType.Magnet);
		}

		public void addFriendToCollection(MonsterType monsterType) {
			UserMonsterTO userMonster = getMonster (monsterType);
			
			if (userMonster == null) {
				mMonsters.Add(monsterType, UserMonsterTO.create (monsterType));
			MarkToSave ();
			}
		}

		public bool getMonsterStatus(Monster monster) {
			UserMonsterTO um = getMonster (monster.MonsterType);
			bool status = false;
			if (um != null) {
				status = um.isReady;
			}
			return status;
		}

		public void setMonsterStatus(Monster monster) {
			UserMonsterTO um = getMonster (monster.MonsterType);
			um.isReady = monster.IsReady;
		MarkToSave ();
		}

		public void setMonsterStatus(MonsterType monsterType, bool isReady) {
			UserMonsterTO um = getMonster (monsterType);
			um.isReady = isReady;
		MarkToSave ();
		}

		public int getMonsterGage(Monster monster) {
			UserMonsterTO um = getMonster (monster.MonsterType);
			return um.gage;
		}
		public void setMonsterGage(Monster monster)	{
			UserMonsterTO um = getMonster (monster.MonsterType);
			um.gage = monster.Gage;
		MarkToSave ();
		}

		public float getMonsterGageValue(Monster monster) {
			UserMonsterTO um = getMonster (monster.MonsterType);
			return um.gageValue;
		}
		public void setMonsterGageValue(Monster monster) {
			UserMonsterTO um = getMonster (monster.MonsterType);
			um.gageValue = monster.GageValue;
		MarkToSave ();
		}

		public int getNewAvailableAccessorie() {
			return NewAvailableAccessorie;
		}

		public void setNewAvailableAccessorie(int itemId) {
			NewAvailableAccessorie = itemId;
			MarkToSave ();
		}

		public void resetNewAvailableAccessories() {
			NewAvailableAccessorie = -1;
			MarkToSave ();
		}

		public MonsterAccessoryTO getMonsterAccessory(Monster monster, int categoryId) {
			return getMonsterAccessory (monster.MonsterType, categoryId);
		}

		public MonsterAccessoryTO getMonsterAccessory(MonsterType monsterType, int categoryId) {
			UserMonsterTO um = getMonster (monsterType);
			
			if (um.monsterAccessories == null) {
				um.monsterAccessories = new  MonsterAccessoryTO[5];
			}
			if (um.monsterAccessories.Length < categoryId) {
				Array.Resize<MonsterAccessoryTO>(ref  um.monsterAccessories, 5);
			}
			if (um.monsterAccessories [categoryId] != null) {
				return um.monsterAccessories [categoryId];
			}
			return null;
		}

		public void updateMonsterAccessory(Monster monster, int categoryId, MonsterAccessoryTO monsterItem) {
			UserMonsterTO um = getMonster (monster.MonsterType);

			if (um.monsterAccessories == null) {
				um.monsterAccessories = new MonsterAccessoryTO[5];
			}
			if (um.monsterAccessories.Length < categoryId) {
				Array.Resize<MonsterAccessoryTO>(ref  um.monsterAccessories, 5);
			}
			um.monsterAccessories [categoryId] = monsterItem;

			MarkToSave ();
		}

		
		public bool HasMonster(Monster monster) {
			return HasMonster (monster.MonsterType);
		}
		public bool HasMonster(MonsterType monsterType) {
			return mMonsters.ContainsKey (monsterType);
		}

		public Monster[] getCollectedMonsters { 
			get {
				List<Monster> monsters = new List<Monster>();
				addFirstFriendsToCollection ();
				foreach (UserMonsterTO m in mMonsters.Values) {
					string collectedMonsterType = m.type.ToString ();
					if (!string.IsNullOrEmpty(collectedMonsterType)) {
						Monster monster = Resources.Load ("Gameplay/Monsters/" + collectedMonsterType) as Monster;
						if (monster != null) {
							monster.reset ();
							monster.IsReady = m.isReady;
							monster.Gage = m.gage;
							monster.GageValue = m.gageValue;
							monster.LastUse = getMonsterLastUsed(m.type);
							monster.LevelFaled = m.levelFaled;
							//monster.EmotionType = m.monsterEmotionType;
							monster.updateEmotionType ();
							monsters.Add (monster);
						}
					}
				}
			return monsters.ToArray();
			}
		}

	#endregion

	public string toJson()
	{
		updateLevelArray ();
		updateMonsterArray ();

		string json = JsonUtility.ToJson (this);
		return json;
	}



	public bool Merge(UserDataTO withData)
	{
		int mergeDifference = 0;
		if (
			withData == null
			||
			(
			    !withData.UserId.Equals (SaveStatController.GuestUserId)
			    &&
			    !UserId.Equals (withData.UserId)
			)) {
			return false;
		}


		if (HighestOpenLevel < withData.HighestOpenLevel) {
			HighestOpenLevel = withData.HighestOpenLevel; mergeDifference++;
		}

		if (LastPlayingLevel != withData.LastPlayingLevel && withData.LastPlayingLevel <= HighestOpenLevel) {
			LastPlayingLevel = withData.LastPlayingLevel; mergeDifference++;
		}
		if (LastMonsterIndex != withData.LastMonsterIndex) {
			LastMonsterIndex = withData.LastMonsterIndex; mergeDifference++;
		}

		if (LastLetterGroup < withData.LastLetterGroup) {
			LastLetterGroup = withData.LastLetterGroup; mergeDifference++;
		}

		if (LastPettingZoneTutorial < withData.LastPettingZoneTutorial) {
			LastPettingZoneTutorial = withData.LastPettingZoneTutorial; mergeDifference++;
		}

		if (BonusPuzzleTutorialCount < withData.BonusPuzzleTutorialCount) {
			BonusPuzzleTutorialCount = withData.BonusPuzzleTutorialCount; mergeDifference++;
		}


		foreach (UserLevelTO withLevel in withData.Levels) {
			UserLevelTO level = getLevel (withLevel.id);

			if (level == null) {
				mLevels.Add (withLevel.id, withLevel);
			} else {
				if (level.score < withLevel.score) {
					level.score = withLevel.score;
					mergeDifference++;
				}
				if (level.stars < withLevel.stars) {
					level.stars = withLevel.stars;
					mergeDifference++;
				}
			}
		}

		foreach (UserMonsterTO withMonster in withData.Monsters) {
			UserMonsterTO monster = getMonster (withMonster.type);
			if (monster == null) {
				mMonsters.Add (withMonster.type, withMonster); mergeDifference++;
			} else {
				if (monster.gage < withMonster.gage) {
					monster.gage = withMonster.gage; mergeDifference++;
					if (monster.gageValue < withMonster.gageValue) {
						monster.gageValue = withMonster.gageValue; mergeDifference++;
					}
				} else if (monster.gageValue < withMonster.gageValue) {
					monster.gageValue = withMonster.gageValue; mergeDifference++;
				}

				if (withMonster.isReady) {
					monster.isReady = withMonster.isReady; mergeDifference++;
				}

				if (monster.monsterLastUsed < withMonster.monsterLastUsed) {
					monster.monsterLastUsed = withMonster.monsterLastUsed; mergeDifference++;
				}		
			}
		}

/*
		foreach (UserLevelTO level in Levels) {
			UserLevelTO withLevel = withData.getLevel (level.id);
			if(withLevel != null) {
				if (level.score < withLevel.score) {
					level.score = withLevel.score; mergeDifference++;
				}
				if (level.stars < withLevel.stars) {
					level.stars = withLevel.stars; mergeDifference++;
				}
			}
		}

		foreach (UserMonsterTO monster in Monsters) {
			UserMonsterTO withMonster = withData.getMonster (monster.type);
			if (withMonster != null) {
				if (monster.gage < withMonster.gage) {
					monster.gage = withMonster.gage; mergeDifference++;
					if (monster.gageValue < withMonster.gageValue) {
						monster.gageValue = withMonster.gageValue; mergeDifference++;
					}
				} else if (monster.gageValue < withMonster.gageValue) {
					monster.gageValue = withMonster.gageValue; mergeDifference++;
				}

				if (withMonster.isReady) {
					monster.isReady = withMonster.isReady; mergeDifference++;
				}

				if (monster.monsterLastUsed < withMonster.monsterLastUsed) {
					monster.monsterLastUsed = withMonster.monsterLastUsed; mergeDifference++;
				}
			}
		}
*/

		if (mergeDifference > 0) {
			LogConntroller.Instance.Log ("Merge:  " + mergeDifference.ToString () + " mergers were found.");
		}
		return (mergeDifference > 0);
	}

	public static UserDataTO create(string json, string userId)
	{
		UserDataTO userData = JsonUtility.FromJson<UserDataTO> (json);
		Debug.Log (json);
		userData.UserId = userId;
		userData.OrganizeLevel ();
		userData.OrganizeMonsters ();

		return userData;
	}


}
