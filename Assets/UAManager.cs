using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class UAManager : MonoBehaviour
{


    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void SendCustomEvent(UACustomEventType eventType, Dictionary<string, object> eventData = null)
    {
        if(eventType == UACustomEventType.GameStart)
        {
            Analytics.CustomEvent("gameStart");
        }
        else if(eventType == UACustomEventType.StartNewLvl)
        {
            if (eventData.ContainsKey("LevelNum"))
            {
                Analytics.CustomEvent("StartLevel_"+eventData["LevelNum"]);
            }
        }
    }


}

public enum UACustomEventType
{
    GameStart,
    StartNewLvl
}
