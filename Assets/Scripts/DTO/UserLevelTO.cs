using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UserLevelTO {

	public int id;
	public int score;
	public int sucsessScore;
	public int stars;

	public static UserLevelTO create(int levelId, int score, int stars, int sucsessScore)
	{
		UserLevelTO level = new UserLevelTO ();
		level.id = levelId;
		level.score = score;
		level.stars = stars;
		level.sucsessScore = sucsessScore;
		return level;
	}

}
