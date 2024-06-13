using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HebrewSupport {

	// avoid unicode chars in code
	private const char FirstHebChar = (char)1488; //א
	private const char LastHebChar = (char)1514; //ת

	public static bool IsHebrew(char c)
	{
		return c >= FirstHebChar && c <= LastHebChar;
	}

	public static bool IsHebrew(string text)
	{
		char[] charArray = text.ToCharArray();

		for (int i = 0; i <= charArray.Length - 1; i++) {

			if (IsHebrew (charArray [i])) {
				return true;
			}
		}
		return false;
	}


	public static string Reverse (string text)
	{
		string theLineChars = "\n\r";
		string theStraightChars = "";

		theStraightChars = "0123456789" + theStraightChars;
		theStraightChars = "./:-" + theStraightChars;
		theStraightChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" + theStraightChars;


		string theString = text;
		string theReverse = "";
		string theReverseArea = "";
		string theStraightBuffer = "";
		int theLength = theString.Length;
		for (int i = 0 ;i < theLength ; i++) {
			if (theLineChars.IndexOf(theString[i]) >= 0) {
				if (theStraightBuffer != "") {
					theReverse=theStraightBuffer + theReverse;
					theStraightBuffer = "";
				}
				theReverse=theReverse + theString[i];
			} else {
				if (theStraightChars.IndexOf(theString[i]) >= 0) {
					theStraightBuffer = theStraightBuffer + theString[i];
				} else {
					if (theStraightBuffer != "") {
						theReverse=theStraightBuffer + theReverse;
						theStraightBuffer = "";
					}
					theReverse=theString[i] + theReverse;
				}
			}
			if (theString[i] == '\r') {
				theReverseArea=theReverseArea + theReverse;
				theReverse = "";
			}
		}
		if (theStraightBuffer != "") {
			theReverse=theStraightBuffer + theReverse;
			theStraightBuffer = "";
		}
		theReverseArea=theReverseArea + theReverse;
		return theReverseArea;

//		ArabicSupport.ArabicFixer.Fix(text, false, false);

/*
		char[] charArray = text.ToCharArray ();
		Array.Reverse (charArray);
		return new string (charArray);
*/
	}

	public static TextAnchor FixAlign(TextAnchor mainAnchor)
	{
		TextAnchor newAlign = mainAnchor;
		switch (mainAnchor) {

		case TextAnchor.UpperLeft:
			newAlign = TextAnchor.UpperRight;
			break;
		case TextAnchor.UpperCenter:
			break;
		case TextAnchor.UpperRight:
			newAlign = TextAnchor.UpperLeft;
			break;

		case TextAnchor.MiddleLeft:
			newAlign = TextAnchor.MiddleRight;
			break;
		case TextAnchor.MiddleCenter:
			break;
		case TextAnchor.MiddleRight:
			newAlign = TextAnchor.MiddleLeft;
			break;

		case TextAnchor.LowerLeft:
			newAlign = TextAnchor.LowerRight;
			break;
		case TextAnchor.LowerCenter:
			break;
		case TextAnchor.LowerRight:
			newAlign = TextAnchor.LowerLeft;
			break;
		}
		return newAlign;
	}







}
