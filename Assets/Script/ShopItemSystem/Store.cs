using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Store", menuName = "Scriptable Objects/Store")]

public class Store : ScriptableObject
{
    public string StoreName;
    [TextArea] public string StoreDescription;
    public List<ItemData> StoreItems;
    public ShopThemePackSO shopThemePack;
}

public enum StoreType
{
    ClothStore,
    DrinkStore,
    AcgStore,
    SuperMarket,
    Bar,
    ClothesVendors,
    DrinkVendors,
    FoodVendors,
    GameVendors
}