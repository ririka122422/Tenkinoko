using System.Collections.Generic;
using UnityEngine;
using System; // 用於 Action 事件

// 定義背包格子 (資料結構)
[Serializable]
public class InventorySlot
{
    public ItemData item;
    public int quantity;

    public InventorySlot(ItemData _item, int _count)
    {
        item = _item;
        quantity = _count;
    }

    public void AddQuantity(int value)
    {
        quantity += value;
    }
}

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("資料庫")]
    // ★ 請在 Inspector 把所有製作好的 ItemData 都拉進這個 List
    public List<ItemData> AllGameItems = new List<ItemData>();

    [Header("Debug")]
    public List<InventorySlot> myBag = new List<InventorySlot>();
    public event Action OnInventoryChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initilize(GameSaveData gameSaveData)
    {
        LoadInventory(gameSaveData.inventoryList);
    }

    // === 核心功能：增加物品 ===
    public void AddItem(ItemData item, int count)
    {
        // 1. 檢查背包裡是否已經有這個物品
        InventorySlot foundSlot = myBag.Find(x => x.item == item);

        if (foundSlot != null)
        {
            // A. 如果有，堆疊數量
            foundSlot.AddQuantity(count);
        }
        else
        {
            // B. 如果沒有，建立新格子
            myBag.Add(new InventorySlot(item, count));
        }

        Debug.Log($"獲得了 {item.itemName} x {count}");

        // 2. 通知 UI 更新
        if (OnInventoryChanged != null)
        {
            OnInventoryChanged.Invoke();
        }
    }

    // [新增] 移除物品
    public void RemoveItem(ItemData item, int count)
    {
        InventorySlot foundSlot = myBag.Find(x => x.item == item);

        if (foundSlot != null)
        {
            foundSlot.quantity -= count;

            if (foundSlot.quantity <= 0)
            {
                // 如果數量歸零，從列表中移除
                myBag.Remove(foundSlot);
            }

            Debug.Log($"移除了 {item.itemName} x {count}");

            // 通知 UI 更新
            if (OnInventoryChanged != null)
            {
                OnInventoryChanged.Invoke();
            }
        }
        else
        {
            Debug.LogWarning($"嘗試移除不存在的物品: {item.itemName}");
        }
    }

    // [新增] 根據類型取得背包內的物品列表
    public List<InventorySlot> GetItemsByType(ItemType type)
    {
        // 使用 List.FindAll 來篩選
        return myBag.FindAll(slot => slot.item.itemType == type);
    }
    // [新增] 根據「多個」類型取得背包內的物品列表
    public List<InventorySlot> GetItemsByTypes(List<ItemType> types)
    {
        // 如果傳入的清單包含該物品的類型，就把它加進結果裡
        return myBag.FindAll(slot => types.Contains(slot.item.itemType));
    }
    // 取得目前所有物品 (給 UI 讀取用)
    public List<InventorySlot> GetInventory()
    {
        return myBag;
    }

    // --- 新增：透過 ID 找 ItemData 的輔助方法 ---
    public ItemData GetItemDataByID(string id)
    {
        return AllGameItems.Find(item => item.id == id);
    }

    // --- 新增：讀取存檔 (Load) ---
    public void LoadInventory(List<InventorySaveData> saveDataList)
    {
        myBag.Clear(); // 清空背包

        foreach (var data in saveDataList)
        {
            // 透過 ID 找回原本的 ScriptableObject
            ItemData item = GetItemDataByID(data.ItemID);
            if (item != null)
            {
                InventorySlot newSlot = new InventorySlot(item, data.Amount);
                myBag.Add(newSlot);
            }
            else
            {
                Debug.LogWarning($"[InventoryManager] 讀檔錯誤：找不到 ID 為 {data.ItemID} 的物品，請確認 AllGameItems 清單。");
            }
        }

        // 通知 UI 刷新
        OnInventoryChanged?.Invoke();
    }

    // --- 新增：產生存檔資料 (Save) ---
    public List<InventorySaveData> GetInventorySaveData()
    {
        List<InventorySaveData> saveDataList = new List<InventorySaveData>();

        foreach (var slot in myBag)
        {
            if (slot.item != null)
            {
                InventorySaveData data = new InventorySaveData();
                data.ItemID = slot.item.id; // 存 ID
                data.Amount = slot.quantity; // 存數量
                saveDataList.Add(data);
            }
        }
        return saveDataList;
    }
}