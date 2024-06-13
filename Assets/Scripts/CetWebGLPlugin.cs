using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class CetWebGLPlugin {
	#if !UNITY_IOS && !UNITY_ANDROID
	[DllImport("__Internal")]
	public static extern bool IsConnected();

	[DllImport("__Internal")]
	public static extern string GetUserId();

	[DllImport("__Internal")]
	public static extern string GetUserData();

	[DllImport("__Internal")]
	public static extern void SetUserData(string jsonData);

	#endif


/*
	[DllImport("__Internal")]
	private static extern void Hello();

	[DllImport("__Internal")]
	private static extern void HelloString(string str);

	[DllImport("__Internal")]
	private static extern void PrintFloatArray(float[] array, int size);

	[DllImport("__Internal")]
	private static extern int AddNumbers(int x, int y);

	[DllImport("__Internal")]
	private static extern string StringReturnValueFunction();

	[DllImport("__Internal")]
	private static extern void BindWebGLTexture(int texture);

*/

	public void testJS()
	{
//		buttonText.text = GetUserId ();

//		string userData = GetUserData ();
//		buttonText.text += " - " + userData;
//		SetUserData (userData);

/*
		Hello();
		HelloString("This is a string.");

		float[] myArray = new float[10];
		PrintFloatArray(myArray, myArray.Length);

		int result = AddNumbers(5, 7);
		buttonText.text += " - " + result.ToString ();

		Debug.Log(result);

		buttonText.text += " - " + StringReturnValueFunction();
		Debug.Log(StringReturnValueFunction());

		var texture = new Texture2D(0, 0, TextureFormat.ARGB32, false);
		BindWebGLTexture(texture.GetNativeTextureID());
*/
	
	}

}
