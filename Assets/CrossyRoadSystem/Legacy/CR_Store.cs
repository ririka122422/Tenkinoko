using TMPro;
using UnityEngine;

public class CR_Store : MonoBehaviour, INavigableTarget
{
    [Header("UI設定")]
    [SerializeField] TMP_Text LocationName;

    [Header("地點資訊設定")]
    public Transform OutDoorLocation;
    public GameObject LocationCanva;
    public Transform EnterTrigger;
    public string buildingName = "地點名稱";
    public string buildingDescription = "地點描述";
    public GameObject HintArrow;

    public StoreType StoreType;

    public void Initilize()
    {
        ToggleInfoUI(false);
        HideLocationHintArrow();
        LocationName.text = $"{buildingName}";
    }

    // 當玩家進入或離開大碰撞箱時，子物件會呼叫這個方法
    public void ToggleInfoUI(bool show)
    {
        LocationCanva.SetActive(show);
    }

    // 當玩家精準踩上小碰撞箱時，子物件會呼叫這個方法
    public void EnterBuilding()
    {
        Store store = GetStortByType(StoreType);
        
        if (store == LE_ShoppingStreet.Instance.Bar)
        {
            if (Kaoru.Instance.Favorability < 60)
            {
                LE_ShoppingStreet.Instance.StartBarWarningSequence();
                return; // 阻止開啟商店
            }
        }
        ShopManager.Instance.OpenShop(store);
    }
    public void ExitBuild()
    {
        Store store = GetStortByType(StoreType);

        if (store == LE_ShoppingStreet.Instance.Bar)
        {
            if (Kaoru.Instance.Favorability < 60)
            {
                LE_ShoppingStreet.Instance.StartBarWarningSequence();
                return; // 阻止開啟商店
            }
        }
        ShopManager.Instance.CloseShop();
    }

    public Transform SetAtArrowTarget()
    {
        return EnterTrigger.transform;
    }


    // 實作介面方法：回傳導航目標座標
    public Transform GetTargetTransform()
    {
        return EnterTrigger.transform;
    }

    public void ShowLocationHintArrow()
    {
        if (HintArrow != null) HintArrow.SetActive(true);
    }

    public void HideLocationHintArrow() // 修正錯字
    {
        if (HintArrow != null) HintArrow.SetActive(false);
    }


    public Store GetStortByType(StoreType storeType)
    {
        LE_ShoppingStreet ShoppingStreet = LE_ShoppingStreet.Instance;
        LE_NightMarket NightMarket = LE_NightMarket.Instance;

        switch(storeType)
        {
            case StoreType.ClothStore:
                return ShoppingStreet.ClothStore;
            case StoreType.DrinkStore:
                return ShoppingStreet.DrinkStore;
            case StoreType.AcgStore:
                return ShoppingStreet.ACG_Store;
            case StoreType.SuperMarket:
                return ShoppingStreet.SuperMarket;
            case StoreType.Bar:
                return ShoppingStreet.Bar;
            case StoreType.ClothesVendors:
                return NightMarket.ClothesVendors;
            case StoreType.DrinkVendors:
                return NightMarket.DrinkVendors;
            case StoreType.FoodVendors:
                return NightMarket.FoodVendors;
            case StoreType.GameVendors:
                return NightMarket.GameVendors;
            default:
                Debug.LogWarning($"未知地點{storeType}");
                return ShoppingStreet.ClothStore;
        }
    }
}
