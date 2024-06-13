using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class DefaultAnalitics : MonoBehaviour, IAnalitics {

	public void init() {
		//Analytics.EnableCustomEvent(true);
	}

	public void StopSession() {
		/*if (GoogleAnalytics != null) {
				GoogleAnalytics.StopSession ();
			}*/
	}

	public void StartSession() {
		/*	if (GoogleAnalytics != null) {
				GoogleAnalytics.StartSession ();
			}*/
	}

	public void TreckScreen(string screenName) {
		/*if (GoogleAnalytics != null) {
			GoogleAnalytics.LogScreen (screenName);
		}*/
		AnalyticsResult res = AnalyticsEvent.Custom("appview", new Dictionary<string, object> { { "Screen Name", screenName } });
	}

	public void TreckEvent(string category, string action, string label, long value) {
		/*	if (GoogleAnalytics != null) {
				GoogleAnalytics.LogEvent (category.ToString(), action, label, value);
			}*/
		AnalyticsResult res =	AnalyticsEvent.Custom(category, new Dictionary<string, object> { 
			{ "action", action },
			{ "label", label },
			{ "value", value },
		});
	}

	public void AddTransaction(string transactionId, double revenue, string currencyCode) {
		/*if (GoogleAnalytics != null) {
			GoogleAnalytics.LogTransaction(transactionId, "InApp", revenue, 0f, 0f, currencyCode);
		}*/
		AnalyticsResult res = AnalyticsEvent.Custom("InApp", new Dictionary<string, object> {
			{ "transactionId", transactionId },
			{ "revenue", revenue },
			{ "currencyCode", currencyCode },
		});
	}



}
