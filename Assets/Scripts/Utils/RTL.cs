using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class RTL {

//	public static string punctuation = "ְֱֳִֵֶַָֻּׁׂ"; // hebrew
//	public static string punctuation = "ְֱֳִֵֶַָֻּׁׂ ֲ";
	public static string punctuation = "ְֱֳִֵֶַָֻּׁׂ ֲֹ";

//	public static string LastLetterExceptions = "ןףבדםטזרשׁ";
	public static string LastLetterExceptionsShva = "ןףבדםטזרשׁחלקת";




	public static string Clean(string text)
	{
		return text;
	}

	public static string CleanLetter(string text, bool isLastLetter = false)
	{
		string newText = text.Replace('ַ', 'ָ');

		if (isLastLetter) {
			if (LastLetterExceptionsShva.Contains (newText)) {
				newText += "ְ";
			}
		}
		return newText;
	}



}
