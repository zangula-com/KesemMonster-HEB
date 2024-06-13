using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class AppsFlyerController : MonoBehaviour {
	public static AppsFlyerController Instance = null;

	void Awake()
	{
		if (Instance == null) {
			Instance = this;
			DontDestroyOnLoad (gameObject);
			SingletonLoader.CheckSingleton();
		} else if (Instance != this) {
			Destroy (gameObject);
		}
	}

	public void init() {
		#if UNITY_IOS
			// Mandatory - set your AppsFlyer’s Developer key.
			AppsFlyer.setAppsFlyerKey ("YpTFrPoCsmLdFTuBJFDooF"); // DEV_KEY
			// Mandatory - set your apple app ID
			// NOTE: You should enter the number only and not the "ID" prefix
			AppsFlyer.setAppID ("1236525196"); // YOUR_APP_ID_HERE
			AppsFlyer.trackAppLaunch ();
		#elif UNITY_ANDROID
			// Mandatory - set your Android package name
			AppsFlyer.setAppID ("com.cet.monsterofkesem"); // YOUR_ANDROID_PACKAGE_NAME_HERE
			// Mandatory - set your AppsFlyer’s Developer key.
			AppsFlyer.init ("YpTFrPoCsmLdFTuBJFDooF"); // DEV_KEY
		#endif
	}

	public void AddTransaction(PurchaseEventArgs args) {
		Dictionary<String, string> eventValue = new Dictionary<string, string>();
		eventValue.Add(AFInAppEvents.REVENUE, args.purchasedProduct.metadata.localizedPriceString);
		eventValue.Add(AFInAppEvents.CONTENT_TYPE, "IaApp");
		eventValue.Add(AFInAppEvents.CONTENT_ID, args.purchasedProduct.transactionID);
		eventValue.Add(AFInAppEvents.CURRENCY,args.purchasedProduct.metadata.isoCurrencyCode);
		AppsFlyer.trackRichEvent("Open All Levels",eventValue);
	}

}
