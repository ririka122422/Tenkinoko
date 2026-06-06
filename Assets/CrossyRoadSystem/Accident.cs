using UnityEngine;

public class Accident
{
    public string AccidentName;
    public AccidentType AccidentType;
    public Accident(string name, AccidentType type)
    {
        AccidentName = name;
        AccidentType = type;
    }
    public virtual void AccidentEvent()
    {
        //Debug.Log($"發生 {AccidentName}");
    }
}
public enum AccidentType
{
    None,
    CarCrash,
    BikeCrash,
    ScooterCrash,
    RunOutOfSp
}

// 新增：車輛互撞的專屬事件 (不影響玩家 HP)
public class VehicleCollisionAccident : Accident
{
    public CR_RoadObject VehicleA;
    public CR_RoadObject VehicleB;

    // 將兩台車的 GameObject 傳入，方便印出名字或後續處理
    public VehicleCollisionAccident(CR_RoadObject a, CR_RoadObject b) : base("車輛追撞", AccidentType.CarCrash)
    {
        VehicleA = a;
        VehicleB = b;
    }

    public override void AccidentEvent()
    {
        base.AccidentEvent();
        //Debug.Log($"【交通意外】 {VehicleA.name} 與 {VehicleB.name} 發生了追撞！");
        VehicleA.RecycleSelf();
        VehicleB.RecycleSelf();
        // 如果未來有需要，可以在這裡加入產生爆炸特效、音效，或是呼叫警察車的邏輯
    }
}
// ... 之前的類別定義保持不變 ...

// 1. 貨車/汽車車禍
public class CarCrashAccident : Accident
{
    public CarCrashAccident() : base("貨車車禍", AccidentType.CarCrash) { }

    public override void AccidentEvent()
    {
        base.AccidentEvent();
        int rand = Random.Range(1, 101);

        if (rand <= 30) 
        {
            CR_PlayerController.Instance.ShowFeedback("啊！", 1f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(0.5f);
        }
        else if (rand <= 90) 
        {
            Player.Instance.addMoney(-100);
            CR_PlayerController.Instance.ShowFeedback("掉錢\n-100元", 0.5f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(1f);
        }
        else
        {
            Player.Instance.addMoney(-200);
            CR_PlayerController.Instance.ShowFeedback("昏迷...", 2f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(2f);
            CrossyRoadGameController.Instance.RestartRoute(1f); 
        }
    }
}
/*
// 2. 機車擦撞
public class ScooterCrashAccident : Accident
{
    public ScooterCrashAccident() : base("機車擦撞", AccidentType.ScooterCrash) { }

    public override void AccidentEvent()
    {
        base.AccidentEvent();
        int rand = Random.Range(1, 101);

        if (rand <= 79) // 輕傷
        {
            Player.Instance.addMoney(-500);
            CR_PlayerController.Instance.ShowFeedback("輕傷！\n-500元", 1f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(0.5f);
        }
        else if (rand <= 99) // 重傷 (改為重新過馬路)
        {
            Player.Instance.addMoney(-3000);
            CR_PlayerController.Instance.ShowFeedback("重傷昏迷...\n-3000元\n回到起點", 1.5f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(1.5f);
            CrossyRoadGameController.Instance.RestartRoute(1.5f); // 【修改】
        }
        else // 死亡
        {
            CR_PlayerController.Instance.ShowFeedback("死亡結局...", 2f);
            CR_PlayerController.Instance.TriggerStunAndInvincible(2f);
            CrossyRoadGameController.Instance.DeathAndReturnHome("被機車猛烈撞飛", 2f); // 【修改】
        }
    }
}
*/
/*
// 4. 體力耗盡
public class RunOutOfSpAccident : Accident
{
    public RunOutOfSpAccident() : base("體力透支", AccidentType.RunOutOfSp) { }

    public override void AccidentEvent()
    {
        base.AccidentEvent();

        Player.Instance.addMoney(-500);
        CR_PlayerController.Instance.ShowFeedback("體力透支...\n被送回家", 1.5f);
        CR_PlayerController.Instance.TriggerStunAndInvincible(1.5f);
        CrossyRoadGameController.Instance.RestartRoute(0.5f); // 【修改】體力耗盡也改為回到起點重新開始
    }
}*/

// 3. 腳踏車擦撞
public class BikeCrashAccident : Accident
{
    public BikeCrashAccident() : base("腳踏車擦撞", AccidentType.BikeCrash) { }

    public override void AccidentEvent()
    {
        base.AccidentEvent();
        CR_PlayerController.Instance.ShowFeedback("唉呦！", 1f);
        CR_PlayerController.Instance.TriggerStunAndInvincible(0.5f);

    }
}
