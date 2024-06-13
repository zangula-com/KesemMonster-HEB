using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ShefygUtils : MonoBehaviour
{
    private static ShefygUtils instance = null;
    public static ShefygUtils Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ShefygUtils();
            }
            return instance;
        }
    }

    public ShefygUtils()
    {
        instance = this;
    }

    public static void ClearGuestInfo()
    {
        PlayerPrefs.DeleteKey("LocalState_guest");
    }

    public static string GetRandString(int size)
    {
        string ans = "";

        for (int i = size; i > 0; i--)
        {
            int randType = Random.Range(1, 1000000) % 3;

            int charCode = 0;
            switch (randType)
            {
                case 0:
                    charCode = Random.Range(48, 58);
                    break;
                case 1:
                    charCode = Random.Range(65, 91);
                    break;
                case 2:
                    charCode = Random.Range(97, 122);
                    break;


            }

            char c = Convert.ToChar(charCode);
            ans += c;
        }


        return ans;
    }

    public void InstanciateFromResources(string resourcePath, float waitTime, Action<string, bool, GameObject> handleAssetLoaded)
    {
        try
        {
            LoggerUtils.LogMessage("[ShefygUtils].InstanciateFromResources - 10 Path: " + resourcePath);
            GameObject goLoader = Instantiate(Resources.Load(resourcePath) as GameObject);
            LoggerUtils.LogMessage("[ShefygUtils].InstanciateFromResources - 20 Path: " + resourcePath);
            handleAssetLoaded(resourcePath, true, goLoader);
            LoggerUtils.LogMessage("[ShefygUtils].InstanciateFromResources - 30 Path: " + resourcePath);
        }
        catch (System.Exception)
        {
            StartCoroutine(WaitAndGetAsset(resourcePath,
            waitTime, handleAssetLoaded));
        }
    }

    IEnumerator WaitAndGetAsset(string resourcePath, float waitTime, Action<string, bool, GameObject> handleAssetLoaded)
    {
        LoggerUtils.LogMessage("[ShefygUtils].WaitAndGetAsset - 10 Path: " + resourcePath);

        yield return new WaitForSecondsRealtime(waitTime);
        InstanciateFromResources(resourcePath, waitTime, handleAssetLoaded);
    }

    public void LoadResourceAsGameObj(string assPath, Action<string, bool, GameObject> handleAssetLoaded)
    {
        InstanciateFromResources(assPath, 0.5f, handleAssetLoaded);
    }
}
