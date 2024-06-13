using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Created by shefyg
/// </summary>
public class LoggerUtils 
{
    private static int MsgCount = 0;
    public static string AppIDStr = "[KESEM]";

    public static void LogMessage(string msg)
    {
        Debug.Log(AppIDStr + "<color=#FF04DC><b> " +"  [LogMsg: " + (++MsgCount) + "]</b></color> - " + msg);
    }

    internal static void LogError(string msg)
    {
        Debug.LogError(AppIDStr + "<color=#FF04DC><b> " + AppIDStr + "  [LogError: " + (++MsgCount) + "]</b></color> - " + msg);
    }
}
