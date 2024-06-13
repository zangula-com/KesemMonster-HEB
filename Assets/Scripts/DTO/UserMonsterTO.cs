using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UserMonsterTO
{
	public MonsterType type;

	public int levelFaled;
	public long lastUsed;
	public MonsterEmotionTypes emotionType;
	public bool isReady;
	public int gage;
	public float gageValue;

	public MonsterAccessoryTO[] monsterAccessories;
	
	public DateTime monsterLastUsed
	{
		set { 
			lastUsed = value.Ticks;
		}	
		get { 
			return new DateTime(lastUsed);
		}
	}


	public static UserMonsterTO create(MonsterType type)
	{
		UserMonsterTO monster = new UserMonsterTO ();
		monster.type = type;
		monster.levelFaled = 0;
		monster.monsterLastUsed = DateTime.Now;
		monster.emotionType = MonsterEmotionTypes.Happy;
		monster.isReady = false;
		monster.gage = 0;
		monster.gageValue = 0;
		monster.monsterAccessories = new MonsterAccessoryTO[5];
		
		return monster;
	}

}