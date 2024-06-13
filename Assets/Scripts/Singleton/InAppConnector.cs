using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;

public class InAppConnector : MonoBehaviour, IStoreListener {

	public static InAppConnector Instance = null;


	public delegate void InAppDelegate();

	public InAppDelegate onPurchaseSucsess;
	public InAppDelegate onPurchaseFail;

	public InAppDelegate onRestoreSucsess;
	public InAppDelegate onRestoreFail;


	IStoreController m_StoreController;          // The Unity Purchasing system.
	IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.

	bool m_IsBuying = false;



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

/*
	void Start () {
		
	}
	
	void Update () {
		
	}

	void OnEnable() {

	}

	void OnDisable() {

	}
*/

	public void init() {
		if (m_StoreController == null) {
			// Begin to configure our connection to Purchasing
			InitializePurchasing ();
		}
	}

	public void InitializePurchasing() {
		// If we have already connected to Purchasing ...

		if (IsInitialized()) {
			// ... we are done here.
			LogConntroller.Instance.Log("InitializePurchasing - twice");
			return;
		}

		LogConntroller.Instance.Log("InitializePurchasing - Start");
		// Create a builder, first passing in a suite of Unity provided stores.
		var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

		// Add a product to sell / restore by way of its identifier, associating the general identifier
		// with its store-specific identifiers.
//		builder.AddProduct(kProductIDConsumable, ProductType.Consumable);
		// Continue adding the non-consumable product.
//		builder.AddProduct(kProductIDNonConsumable, ProductType.NonConsumable);

		builder.AddProduct(GameAssets.Instance.Purchase_AllGame, ProductType.NonConsumable);

		// And finish adding the subscription product. Notice this uses store-specific IDs, illustrating
		// if the Product ID was configured differently between Apple and Google stores. Also note that
		// one uses the general kProductIDSubscription handle inside the game - the store-specific IDs 
		// must only be referenced here. 
//		builder.AddProduct(kProductIDSubscription, ProductType.Subscription, new IDs(){
//			{ kProductNameAppleSubscription, AppleAppStore.Name },
//			{ kProductNameGooglePlaySubscription, GooglePlay.Name },
//		});

		// Kick off the remainder of the set-up with an asynchrounous call, passing the configuration 
		// and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
		UnityPurchasing.Initialize(this, builder);
		LogConntroller.Instance.Log("InitializePurchasing - Done");
	}

	private bool IsInitialized() {
		// Only say we are initialized if both the Purchasing references are set.
		return m_StoreController != null && m_StoreExtensionProvider != null;
	}


	//  
	// --- IStoreListener
	//

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		// Purchasing has succeeded initializing. Collect our Purchasing references.
		LogConntroller.Instance.Log("OnInitialized: PASS");

		// Overall Purchasing system, configured with products for this application.
		m_StoreController = controller;
		// Store specific subsystem, for accessing device-specific store features.
		m_StoreExtensionProvider = extensions;


		extensions.GetExtension<IAppleExtensions> ().RestoreTransactions (result => {
			if (result) {

				LogConntroller.Instance.Log("OnInitialized RestoreTransactions: PASS");

				// This does not mean anything was restored,
				// merely that the restoration process succeeded.
			} else {
				LogConntroller.Instance.Log("OnInitialized RestoreTransactions: Fail");
				// Restoration failed.
			}
		});
	}


	public void OnInitializeFailed(InitializationFailureReason error)
	{
		// Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
		LogConntroller.Instance.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        // Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
        LogConntroller.Instance.Log("OnInitializeFailed InitializationFailureReason:" + error);
    }

	public void purchase () {
		BuyProductID(GameAssets.Instance.Purchase_AllGame);
	}

	void BuyProductID(string productId)
	{
		// If Purchasing has been initialized ...
		if (IsInitialized())
		{
			m_IsBuying = true;

			foreach (Product p in m_StoreController.products.all) {

				LogConntroller.Instance.Log (
					"InitializePurchasing - " +
					"'" + p.definition.id + "'" +
					" - " +
					"'" + p.definition.storeSpecificId + "'" +
					" - " +
					"'" + p.metadata.localizedTitle + "'" +
					" - " +
					"'" + p.metadata.localizedPriceString + "'"
				);
			}

			// ... look up the Product reference with the general product identifier and the Purchasing 
			// system's products collection.
			Product product = m_StoreController.products.WithID(productId);

			// If the look up found a product for this device's store and that product is ready to be sold ... 
			if (product != null && product.availableToPurchase)
			{
				LogConntroller.Instance.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
				// ... buy the product. Expect a response either through ProcessPurchase or OnPurchaseFailed 
				// asynchronously.
				m_StoreController.InitiatePurchase(product);
			}
			// Otherwise ...
			else
			{
				// ... report the product look-up failure situation  
				LogConntroller.Instance.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
			}
		}
		// Otherwise ...
		else
		{
			// ... report the fact Purchasing has not succeeded initializing yet. Consider waiting longer or 
			// retrying initiailization.
			LogConntroller.Instance.Log("BuyProductID FAIL. Not initialized.");
		}
	}


	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) 
	{
		if (string.Equals(args.purchasedProduct.definition.id, GameAssets.Instance.Purchase_AllGame, StringComparison.Ordinal))
		{
			
			if (m_IsBuying == true && UsersController.Instance.PurchaseTransactionID != args.purchasedProduct.transactionID) {
				AppsFlyerController.Instance.AddTransaction (args);
				Analitics.Instance.AddTransaction (args.purchasedProduct.transactionID, (double)args.purchasedProduct.metadata.localizedPrice, args.purchasedProduct.metadata.isoCurrencyCode);
			}

			UsersController.Instance.PurchaseTransactionID = args.purchasedProduct.transactionID;
			LogConntroller.Instance.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			// TODO: The non-consumable item has been successfully purchased, grant this item to the player.

			if(onPurchaseSucsess != null) {
				onPurchaseSucsess ();
			}
		}
		else 
		{
			if(onPurchaseFail != null) {
				onPurchaseFail ();
			}

			LogConntroller.Instance.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
		}
		return PurchaseProcessingResult.Complete;
	}



	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		if(onPurchaseFail != null) {
			onPurchaseFail ();
		}

		// A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
		// this reason with the user to guide their troubleshooting actions.
		LogConntroller.Instance.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
	}

	public void restore () {
		// If Purchasing has not yet been set up ...
		if (!IsInitialized())
		{
			// ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
			LogConntroller.Instance.Log("RestorePurchases FAIL. Not initialized.");
			return;
		}


		// If we are running on an Apple device ... 
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
		{
			m_IsBuying = false;

			// ... begin restoring purchases
			LogConntroller.Instance.Log("RestorePurchases started ...");

			// Fetch the Apple store-specific subsystem.
			var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			// Begin the asynchronous process of restoring purchases. Expect a confirmation response in 
			// the Action<bool> below, and ProcessPurchase if there are previously purchased products to restore.
			apple.RestoreTransactions((result) => {
				// The first phase of restoration. If no more responses are received on ProcessPurchase then 
				// no purchases are available to be restored.
				LogConntroller.Instance.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});

			if (onRestoreSucsess != null) {
				onRestoreSucsess ();
			}
		}
		// Otherwise ...
		else
		{
			// We are not running on an Apple device. No work is necessary to restore purchases.
			LogConntroller.Instance.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
			if (onRestoreFail != null) {
				onRestoreFail ();
			}
		}
	}
}
