using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.SceneManagement;
// Placing the Purchaser class in the CompleteProject namespace allows it to interact with ScoreManager, 
// one of the existing Survival Shooter scripts.

// Deriving the Purchaser class from IStoreListener enables it to receive messages from Unity Purchasing.
public class Purchaser : MonoBehaviour, IStoreListener
{
    public static Purchaser _instance;
    private static IStoreController m_StoreController;          // The Unity Purchasing system.
    private static IExtensionProvider m_StoreExtensionProvider; // The store-specific Purchasing subsystems.


    public static string _gold100 = "gold100";
    public static string coinsfiveh = "cfiveh";
    public static string coinstenh = "ctenh";
    public static string _noAds = "remove_ads";
    public static string _unlockall = "unlocklevel";
    public static string _buyevery = "buyevery";
    public static string _Buyguns = "allguns";

    public static string unlockmode = "unlockmodes";
    public static string all_lifebuy = "all_life";
    public static string _two = "twok";
    public static string _five = "fivek";
    public static string _six = "sixk";
    public static string _eight = "eightk";
    public static string _ten = "tenk";
    public static string _forteen = "fourteenk";
    public static string _eighteen = "eighteenk";
    public static string _twentytwo = "twentytwok";
    public static string _twentysix = "twentysixk";
    public static string _dealall = "dealalls";

    public static string BuyVIP_one = "buy_vip_one";
    public static string BuyVIP_two = "buy_vip_two";
    public static string BuyVIP_three = "buy_vip_three";
    public static string BuyVIP_four = "buy_vip_four";
    public static string BuyVIP_five = "buy_vip_five";
    public static string BuyVIP_six = "buy_vip_six";

    public static string rolldice_mini = "buy_rolldice";
    public static string run_wheel_mini = "buy_wheel";

    public static string buy_coin_1 = "coin_one";
    public static string buy_coin_3 = "coin_three";
    public static string buy_coin_6 = "coin_six";
    public static string buy_coin_10 = "coin_ten";
    public static string buy_coin_15= "coin_fifteen";
    public static string buy_coin_30= "coin_thirty";
    public static string buy_coin_50 = "coin_fifty";
    public static string buy_coin_100 = "coin_hundred";
    public static string buy_coin_150 = "coin_one_fifty";

    public static string buy_currecy_1 = "currecy_one";
    public static string buy_currecy_2 = "currecy_two";
    public static string buy_currecy_3 = "currecy_three";
    public static string buy_currecy_4 = "currecy_four";
    public static string buy_currecy_5 = "currecy_five";
    public static string buy_currecy_10 = "currecy_ten";
    public static string buy_currecy_20 = "currecy_twenty";
    // Google Play Store-specific product identifier subscription product.
    private static string kProductNameGooglePlaySubscription = "com.unity3d.subscription.original";
    void Awake()
    {
        _instance = this;
    }
    void Start()
    {
        // If we haven't set up the Unity Purchasing reference
        if (m_StoreController == null)
        {
            // Begin to configure our connection to Purchasing
            InitializePurchasing();
        }
    }

    public void InitializePurchasing()
    {
        // If we have already connected to Purchasing ...
        if (IsInitialized())
        {
            // ... we are done here.
            return;
        }

        // Create a builder, first passing in a suite of Unity provided stores.
        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());


        builder.AddProduct(_gold100, ProductType.Consumable);
        builder.AddProduct(coinsfiveh, ProductType.Consumable);
        builder.AddProduct(coinstenh, ProductType.Consumable);
        builder.AddProduct(_noAds, ProductType.NonConsumable);
        builder.AddProduct(_dealall, ProductType.NonConsumable);
        builder.AddProduct(_unlockall, ProductType.NonConsumable);
        builder.AddProduct(_buyevery, ProductType.NonConsumable);
        builder.AddProduct(_Buyguns, ProductType.NonConsumable);
        builder.AddProduct(unlockmode, ProductType.NonConsumable);

        builder.AddProduct(BuyVIP_one, ProductType.NonConsumable);
        builder.AddProduct(BuyVIP_two, ProductType.NonConsumable);
        builder.AddProduct(BuyVIP_three, ProductType.NonConsumable);
        builder.AddProduct(BuyVIP_four, ProductType.NonConsumable);
        builder.AddProduct(BuyVIP_five, ProductType.NonConsumable);
        builder.AddProduct(BuyVIP_six, ProductType.NonConsumable);
 
        

    builder.AddProduct(_two, ProductType.Consumable);
        builder.AddProduct(_five, ProductType.Consumable);
        builder.AddProduct(_six, ProductType.Consumable);
        builder.AddProduct(_eight, ProductType.Consumable);
        builder.AddProduct(_ten, ProductType.Consumable);
        builder.AddProduct(_forteen, ProductType.Consumable);
        builder.AddProduct(_eighteen, ProductType.Consumable);
        builder.AddProduct(_twentytwo, ProductType.Consumable);
        builder.AddProduct(_twentysix, ProductType.Consumable);
        builder.AddProduct(rolldice_mini, ProductType.Consumable);
        builder.AddProduct(run_wheel_mini, ProductType.Consumable);
        
        builder.AddProduct(all_lifebuy, ProductType.Consumable);


   
        builder.AddProduct(buy_coin_1, ProductType.Consumable);
        builder.AddProduct(buy_coin_3, ProductType.Consumable);
        builder.AddProduct(buy_coin_6, ProductType.Consumable);
        builder.AddProduct(buy_coin_10, ProductType.Consumable);
        builder.AddProduct(buy_coin_15, ProductType.Consumable);
        builder.AddProduct(buy_coin_30, ProductType.Consumable);
        builder.AddProduct(buy_coin_50, ProductType.Consumable);
        builder.AddProduct(buy_coin_100, ProductType.Consumable);
        builder.AddProduct(buy_coin_150, ProductType.Consumable);

        builder.AddProduct(buy_currecy_1, ProductType.Consumable);
        builder.AddProduct(buy_currecy_2, ProductType.Consumable);
        builder.AddProduct(buy_currecy_3, ProductType.Consumable);
        builder.AddProduct(buy_currecy_4, ProductType.Consumable);
        builder.AddProduct(buy_currecy_5, ProductType.Consumable);
        builder.AddProduct(buy_currecy_10, ProductType.Consumable);
        builder.AddProduct(buy_currecy_20, ProductType.Consumable);

        // Kick off the remainder of the set-up with an asynchrounous call, passing the configuration 
        // and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
        UnityPurchasing.Initialize(this, builder);
    }


    private bool IsInitialized()
    {
        // Only say we are initialized if both the Purchasing references are set.
        return m_StoreController != null && m_StoreExtensionProvider != null;
    }
    
    public void buyCurrency_1()
    {
        BuyProductID(buy_currecy_1);
    }
    public void buyCurrency_2()
    {
        BuyProductID(buy_currecy_2);
    }
    public void buyCurrency_3()
    {
        BuyProductID(buy_currecy_3);
    }
    public void buyCurrency_4()
    {
        BuyProductID(buy_currecy_4);
    }
    public void buyCurrency_5()
    {
        BuyProductID(buy_currecy_5);
    }
    public void buyCurrency_10()
    {
        BuyProductID(buy_currecy_10);
    }
    public void buyCurrency_20()
    {
        BuyProductID(buy_currecy_20);
    }
    public void buyCoin_1()
    {
        BuyProductID(buy_coin_1);
    }
    public void buyCoin_3()
    {
        BuyProductID(buy_coin_3);
    }
    public void buyCoin_6()
    {
        BuyProductID(buy_coin_6);
    }
    public void buyCoin_10()
    {
        BuyProductID(buy_coin_10);
    }
    public void buyCoin_15()
    {
        BuyProductID(buy_coin_15);
    }
    public void buyCoin_30()
    {
        BuyProductID(buy_coin_30);
    }
    public void buyCoin_50()
    {
        BuyProductID(buy_coin_50);
    }
    public void buyCoin_100()
    {
        BuyProductID(buy_coin_100);
    }
    public void buyCoin_150()
    {
        BuyProductID(buy_coin_150);
    }   

    public void buy_roll_dice_mini()
    {
        BuyProductID(rolldice_mini);
    }
    public void buy_run_wheel_mini()
    {
        BuyProductID(run_wheel_mini);
    }
    
    public void unlockmodesz()
    {

        BuyProductID(unlockmode);

    }
    public void Buyguns()
    {

        BuyProductID(_Buyguns);
    }
    public void buyeverything()
    {
        BuyProductID(_buyevery);
    }
    public void BuyGold100()
    {

        BuyProductID(_gold100);
    }
    public void Buycoinsten()
    {

        BuyProductID(coinsfiveh);
    }
    public void Buycoinsfive()
    {

        BuyProductID(coinstenh);
    }
    public void BuyNoAds()
    {
        // Buy the non-consumable product using its general identifier. Expect a response either 
        // through ProcessPurchase or OnPurchaseFailed asynchronously.
        BuyProductID(_noAds);
    }
    // _dealall
    public void Buydeal()
    {
        // Buy the non-consumable product using its general identifier. Expect a response either 
        // through ProcessPurchase or OnPurchaseFailed asynchronously.
        BuyProductID(_dealall);
    }
    public void BuyUnlockAllLevels()
    {
        // Buy the non-consumable product using its general identifier. Expect a response either 
        // through ProcessPurchase or OnPurchaseFailed asynchronously.
        BuyProductID(_unlockall);

    }
    public void all_lifepurchase()
    {
        BuyProductID(all_lifebuy);
    }
    public void BuyVIP_avatar_1()
    {
        BuyProductID(BuyVIP_one);
    }
    public void BuyVIP_avatar_2()
    {
        BuyProductID(BuyVIP_two);
    }
    public void BuyVIP_avatar_3()
    {
        BuyProductID(BuyVIP_three);
    }
    public void BuyVIP_avatar_4()
    {
        BuyProductID(BuyVIP_four);
    }
    public void BuyVIP_avatar_5()
    {
        BuyProductID(BuyVIP_five);
    }
    public void BuyVIP_avatar_6()
    {
        BuyProductID(BuyVIP_six);
    }
    public void BuyTwo()
    {
        BuyProductID(_two);
    }
    public void Buyfive()
    {
        BuyProductID(_five);
    }
    public void Buysix()
    {
        BuyProductID(_six);
    }
    public void Buyeight()
    {
        BuyProductID(_eight);
    }
    public void BuyTen()
    {
        BuyProductID(_ten);
    }
    public void Buyforteen()
    {
        BuyProductID(_forteen);
    }
    public void Buyeighteen()
    {
        BuyProductID(_eighteen);
    }
    public void BuytwentyTwo()
    {
        BuyProductID(_twentytwo);
    }
    public void Buytwentysix()
    {
        BuyProductID(_twentysix);
    }

    void BuyProductID(string productId)
    {
        // If Purchasing has been initialized ...
        if (IsInitialized())
        {
            // ... look up the Product reference with the general product identifier and the Purchasing 
            // system's products collection.
            Product product = m_StoreController.products.WithID(productId);

            // If the look up found a product for this device's store and that product is ready to be sold ... 
            if (product != null && product.availableToPurchase)
            {
                Debug.Log(string.Format("Purchasing product asychronously: '{0}'", product.definition.id));
                // ... buy the product. Expect a response either through ProcessPurchase or OnPurchaseFailed 
                // asynchronously.
                m_StoreController.InitiatePurchase(product);
            }
            // Otherwise ...
            else
            {
                // ... report the product look-up failure situation  
                Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
            }
        }
        // Otherwise ...
        else
        {
            // ... report the fact Purchasing has not succeeded initializing yet. Consider waiting longer or 
            // retrying initiailization.
            Debug.Log("BuyProductID FAIL. Not initialized.");
        }
    }


    // Restore purchases previously made by this customer. Some platforms automatically restore purchases, like Google. 
    // Apple currently requires explicit purchase restoration for IAP, conditionally displaying a password prompt.
    public void RestorePurchases()
    {
        // If Purchasing has not yet been set up ...
        if (!IsInitialized())
        {
            // ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
            Debug.Log("RestorePurchases FAIL. Not initialized.");
            return;
        }

        // If we are running on an Apple device ... 
        if (Application.platform == RuntimePlatform.IPhonePlayer ||
            Application.platform == RuntimePlatform.OSXPlayer)
        {
            // ... begin restoring purchases
            Debug.Log("RestorePurchases started ...");

            // Fetch the Apple store-specific subsystem.
            var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
            // Begin the asynchronous process of restoring purchases. Expect a confirmation response in 
            // the Action<bool> below, and ProcessPurchase if there are previously purchased products to restore.
            apple.RestoreTransactions((result) => {
                // The first phase of restoration. If no more responses are received on ProcessPurchase then 
                // no purchases are available to be restored.
                Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
            });
        }
        // Otherwise ...
        else
        {
            // We are not running on an Apple device. No work is necessary to restore purchases.
            Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
        }
    }


    //  
    // --- IStoreListener
    //

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        // Purchasing has succeeded initializing. Collect our Purchasing references.
        Debug.Log("OnInitialized: PASS");

        // Overall Purchasing system, configured with products for this application.
        m_StoreController = controller;
        // Store specific subsystem, for accessing device-specific store features.
        m_StoreExtensionProvider = extensions;
    }
    
    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
        // Implementation for new version
    }
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
        // Implementation for new version
    }
  
    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        
        if (String.Equals(args.purchasedProduct.definition.id, _gold100, StringComparison.Ordinal))
        {
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_1, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 2);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_2, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 5);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_3, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 10);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_4, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 15);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_5, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 20);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_10, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 50);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_currecy_20, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("kiosk", PlayerPrefs.GetInt("kiosk") + 100);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_1, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") +250);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_3, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_6, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 5000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_10, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 10000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_15, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 20000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_30, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 50000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_50, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 100000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_100, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 500000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, buy_coin_150, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") + 1000000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }       
      
        else if (String.Equals(args.purchasedProduct.definition.id, rolldice_mini, StringComparison.Ordinal))
        {
            PlayerPrefs.SetString("dice_roll_once_purchased", "done");
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, run_wheel_mini, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("achievements" + 18, 1);
            PlayerPrefs.SetString("wheel_roll_once_purchased", "done");
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
            DataCollector.instance.setCoins();
        }
        
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_one, StringComparison.Ordinal))
        {          
            PlayerPrefs.SetInt("avatar_man_selected", 12);
            PlayerPrefs.SetInt("purchased_avatar_man" + 0, 1);
            //Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_two, StringComparison.Ordinal))
        {           
            PlayerPrefs.SetInt("avatar_man_selected", 13);
            PlayerPrefs.SetInt("purchased_avatar_man" + 1, 1);
           // Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_three, StringComparison.Ordinal))
        {           
            PlayerPrefs.SetInt("avatar_man_selected", 14);
            PlayerPrefs.SetInt("purchased_avatar_man" + 2, 1);
           // Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_four, StringComparison.Ordinal))
        {           
            PlayerPrefs.SetInt("avatar_man_selected", 15);
            PlayerPrefs.SetInt("purchased_avatar_man" + 3, 1);
            // Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_five, StringComparison.Ordinal))
        {
           
            PlayerPrefs.SetInt("avatar_man_selected", 16);
            PlayerPrefs.SetInt("purchased_avatar_man" + 4, 1);
           // Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, BuyVIP_six, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("avatar_man_selected", 17);
            PlayerPrefs.SetInt("purchased_avatar_man" + 5, 1);
           // Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            PlayerPrefs.SetString("avatar_purchased", "done");
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _buyevery, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("lvl", 9);

           // AdsManager.Instance.hideBannerMedium();
           // AdsManager.Instance.hideBannertopLeft();
            PlayerPrefs.SetInt("removeads", 10);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        else if (String.Equals(args.purchasedProduct.definition.id, _Buyguns, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 20000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        else if (String.Equals(args.purchasedProduct.definition.id, unlockmode, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("unlockmodes", 10);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }

        else if (String.Equals(args.purchasedProduct.definition.id, coinstenh, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 10000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }

        else if (String.Equals(args.purchasedProduct.definition.id, all_lifebuy, StringComparison.Ordinal))
        {
            // ExaGames.Common.LivesManager.Instance.FillLives();
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _two, StringComparison.Ordinal))
        {
            // PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 1000);
            PlayerPrefs.SetInt("buycoinsz", 2000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _five, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 5000);
            // PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 4000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _six, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 3000);
            //  PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 6000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _eight, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 5000);
            // PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 8000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _ten, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("buycoinsz", 10000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _forteen, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 14000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _eighteen, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 18000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _twentytwo, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 22000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _twentysix, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("totalCash", PlayerPrefs.GetInt("totalCash") + 26000);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
        }

        else if (String.Equals(args.purchasedProduct.definition.id, coinsfiveh, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 500);
            DataCollector.instance.SetValues();
            PlayerPrefs.SetInt("all_time_Coins", PlayerPrefs.GetInt("all_time_Coins") + 500);
            DataCollector.instance.setCoins();
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        // Or ... a non-consumable product has been purchased by this user.
        else if (String.Equals(args.purchasedProduct.definition.id, _noAds, StringComparison.Ordinal))
        {
          
           // AdsManager.Instance.hideBannerMedium();
           // AdsManager.Instance.hideBannertopLeft();
            PlayerPrefs.SetInt("removeads", 10);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
        }

        else if (String.Equals(args.purchasedProduct.definition.id, _dealall, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("lvl", 9);

           // AdsManager.Instance.hideBannerMedium();
          //  AdsManager.Instance.hideBannertopLeft();
            PlayerPrefs.SetInt("removeads", 10);

            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
            DataCollector.instance.SetValues();
        }
        else if (String.Equals(args.purchasedProduct.definition.id, _unlockall, StringComparison.Ordinal))
        {
            PlayerPrefs.SetInt("lvl", 9);
            Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));

        }
        // Or ... an unknown product has been purchased by this user. Fill in additional products here....
        else
        {
            Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
        }

        // Return a flag indicating whether this product has completely been received, or if the application needs 
        // to be reminded of this purchase at next app launch. Use PurchaseProcessingResult.Pending when still 
        // saving purchased products to the cloud, and when that save is delayed. 
        return PurchaseProcessingResult.Complete;
    }
    IEnumerator loadmainmenu()
    {
        for (int aa = 0; aa <= 10; aa++)
        {
            yield return new WaitForSeconds(0);
        }
        SceneManager.LoadScene("MainMenu");
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        // A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing 
        // this reason with the user to guide their troubleshooting actions.
        Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}", product.definition.storeSpecificId, failureReason));
    }
}
