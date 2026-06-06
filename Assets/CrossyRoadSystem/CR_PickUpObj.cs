using System.Collections.Generic;
using UnityEngine;

// 1. 定義所有可能的物品種類
public enum PickUpType
{
    None,                       // 什麼都沒有
    Cash,                       // 現金
    RedEnvelope,                // 紅包
    GhostMarriageRedEnvelope,   // 冥婚紅包
    LotteryTicket,              // 抽獎券
    Receipt,                    // 發票
    TeruTeruBozu                // 晴天娃娃
}

// 2. 用來在 Inspector 面板設定機率與外觀的資料結構
[System.Serializable]
public class PickUpRate
{
    public PickUpType pickUpType;
    [Range(0, 100)] public float probability; // 生成機率 (0~100%)

    [Tooltip("請把 Project 資料夾裡的 Prefab 拖到這裡")]
    public GameObject prefabToSpawn;          // 改為接收 Prefab
}

// 3. 掛在場景生成點上的主程式
public class CR_PickUpObj : MonoBehaviour
{
    [Header("生成機率設定 (總和不需要等於100)")]
    [Tooltip("如果隨機數大於所有機率的總和，就會判定為 None (不生成東西)")]
    public List<PickUpRate> spawnRates;

    private PickUpType currentType = PickUpType.None;
    private PickUpEffect currentEffect = null;

    // 【新增】用來記錄當前生成的實體物件，方便下次清理
    private GameObject spawnedInstance = null;

    // 當包含這個腳本的物件被啟用時 (也就是每次過馬路場景 Active 時) 自動呼叫
    private void OnEnable()
    {
        InitilizePickUp();
    }

    public void InitilizePickUp()
    {
        currentType = PickUpType.None;
        currentEffect = null;

        // 【新增】1. 清理上一次生成的舊物件 (如果有的話)
        if (spawnedInstance != null)
        {
            Destroy(spawnedInstance);
            spawnedInstance = null;
        }

        // 2. 擲骰子決定生成什麼 (0 ~ 100)
        float rand = Random.Range(0f, 100f);
        float cumulative = 0f;
        PickUpRate selectedRate = null;

        foreach (var rate in spawnRates)
        {
            cumulative += rate.probability;
            if (rand <= cumulative)
            {
                selectedRate = rate;
                currentType = rate.pickUpType;
                break;
            }
        }

        // 3. 如果判定為 None，就把自己(碰撞體)關閉
        if (currentType == PickUpType.None)
        {
            gameObject.SetActive(false);
            return;
        }

        // 【修改】4. 實體化 (Instantiate) 抽到的 Prefab，並給予隨機 Y 軸旋轉
        if (selectedRate != null && selectedRate.prefabToSpawn != null)
        {
            // 隨機抽取 0 到 360 度的 Y 軸角度
            float randomY = Random.Range(0f, 360f);

            // 保留原本生成點的 X 軸與 Z 軸旋轉，只替換 Y 軸
            Quaternion randomRotation = Quaternion.Euler(transform.rotation.eulerAngles.x, randomY, transform.rotation.eulerAngles.z);

            // 將 Prefab 生成在這個物件的位置，套用隨機旋轉，並設定為它的子物件
            spawnedInstance = Instantiate(selectedRate.prefabToSpawn, transform.position, randomRotation, transform);
        }

        // 5. 綁定對應的效果
        currentEffect = CreateEffect(currentType);
    }

    // 當玩家碰到這個物件時，由玩家的 Collision 腳本呼叫
    public void OnPickedUp()
    {
        if (currentEffect != null)
        {
            currentEffect.Execute();
        }

        // 撿完後隱藏自己
        gameObject.SetActive(false);
    }

    // 工廠模式：根據 Enum 產生對應的效果類別
    private PickUpEffect CreateEffect(PickUpType type)
    {
        switch (type)
        {
            case PickUpType.Cash: return new CashPickUpEffect();
            case PickUpType.RedEnvelope: return new RedEnvelopePickUpEffect();
            case PickUpType.GhostMarriageRedEnvelope: return new GhostMarriagePickUpEffect();
            case PickUpType.LotteryTicket: return new LotteryTicketPickUpEffect();
            case PickUpType.Receipt: return new ReceiptPickUpEffect();
            case PickUpType.TeruTeruBozu: return new TeruTeruBozuPickUpEffect();
            default: return null;
        }
    }
}

// ==========================================
// 以下為各種物品的具體效果實作 (類似 Accident 的做法)
// ==========================================

public abstract class PickUpEffect
{
    public string PickUpName;
    public PickUpType Type;

    public PickUpEffect(string name, PickUpType type)
    {
        PickUpName = name;
        Type = type;
    }

    public virtual void Execute()
    {
        // 預設行為可以留空，或印出 Log
        // Debug.Log($"撿到了 {PickUpName}");
    }
}

public class CashPickUpEffect : PickUpEffect
{
    public CashPickUpEffect() : base("現金", PickUpType.Cash) { }
    public override void Execute()
    {
        base.Execute();
        int amount = 100; // 假設固定撿到 100 元
        Player.Instance.addMoney(amount);
        CR_PlayerController.Instance.ShowFeedback($"撿到 {amount} 元！", 1f);
    }
}

public class RedEnvelopePickUpEffect : PickUpEffect
{
    public RedEnvelopePickUpEffect() : base("紅包", PickUpType.RedEnvelope) { }
    public override void Execute()
    {
        base.Execute();
        int amount = Random.Range(1, 11); // 隨機 1 ~ 10
        int finalMoney = amount * 100;    // 實際獲得 100 ~ 1000 元

        Player.Instance.addMoney(finalMoney);

        // 【修正】將顯示的文字改成 finalMoney，否則畫面會顯示獲得 1~10 元
        CR_PlayerController.Instance.ShowFeedback($"紅包！\n獲得 {finalMoney} 元", 1.5f);
    }
}

public class GhostMarriagePickUpEffect : PickUpEffect
{
    public GhostMarriagePickUpEffect() : base("冥婚紅包", PickUpType.GhostMarriageRedEnvelope) { }
    public override void Execute()
    {
        base.Execute();
        int amount = Random.Range(1000, 3001); // 隨機 1000 ~ 3000 元
        Player.Instance.addMoney(amount);

        // TODO: 這裡替換成你實際註冊事件的語法
        Debug.LogWarning("【事件觸發】已註冊冥婚事件！姑爺好！");

        CR_PlayerController.Instance.ShowFeedback($"毛毛的紅包...\n獲得 {amount} 元", 2f);
    }
}

public class LotteryTicketPickUpEffect : PickUpEffect
{
    public LotteryTicketPickUpEffect() : base("抽獎券", PickUpType.LotteryTicket) { }
    public override void Execute()
    {
        base.Execute();
        // TODO: 根據你 InventoryManager 實際的 API 調整
        // InventoryManager.Instance.AddItem("LotteryTicket", 1);
        CR_PlayerController.Instance.ShowFeedback("獲得 抽獎券！", 1f);
    }
}

public class ReceiptPickUpEffect : PickUpEffect
{
    public ReceiptPickUpEffect() : base("發票", PickUpType.Receipt) { }
    public override void Execute()
    {
        base.Execute();
        // TODO: 根據你 InventoryManager 實際的 API 調整
        // InventoryManager.Instance.AddItem("Receipt", 1);
        CR_PlayerController.Instance.ShowFeedback("獲得 發票！", 1f);
    }
}

public class TeruTeruBozuPickUpEffect : PickUpEffect
{
    public TeruTeruBozuPickUpEffect() : base("晴天娃娃", PickUpType.TeruTeruBozu) { }
    public override void Execute()
    {
        base.Execute();
        // TODO: 根據你 InventoryManager 實際的 API 調整
        // InventoryManager.Instance.AddItem("TeruTeruBozu", 1);
        CR_PlayerController.Instance.ShowFeedback("獲得 晴天娃娃！", 1f);
    }
}