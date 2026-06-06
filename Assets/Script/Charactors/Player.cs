using System;
using UnityEngine;
using UnityEngine.Events;

public class Player : Charactor
{
    public static Player Instance;
    public override string _charactorDiscription => CharactorDiscription;

    public string CharactorName = "���a";
    public string CharactorDiscription = "--";

    public UnityAction<int> OnAddPlayerMoney;
    public UnityAction<int> OnAddPlayerSP;

    public int Money = 10000;
    [Header("SP �]�w")]
    public int MaxSP = 5;             
    public int SP;             

    [Header("CP �]�w")]
    public int MaxCP = 100;
    public int CP;

    [Header("�w��γ]�w")]
    public int moveStep = 0;   // �i�ʦ���


    [Header("���u�]�w")]
    public int BaseHourlyWage = 250; // ��¦���~��
    public int FiredPenaltyDays = 0;

    [Header("Course Count")]
    public int ClassCount_LoveAndLit = 0;
    public int ClassCount_Humanities = 0;
    public int ClassCount_Entrepreneurship = 0;
    public int ClassCount_FoodScience = 0; // �Q���{���ᤣ��W�Z���Ѽ�


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public override void Initilize(GameSaveData gameSaveData)
    {
        CharactorName = gameSaveData.CharactorName;
        Money = gameSaveData.Money;
        MaxSP = gameSaveData.MaxSP;
        SP = gameSaveData.SP;
        CP = gameSaveData.CP;
        moveStep = gameSaveData.moveStep;
        BaseHourlyWage = gameSaveData.BaseHourlyWage;
        FiredPenaltyDays = gameSaveData.FiredPenaltyDays;

        ClassCount_LoveAndLit = gameSaveData.ClassCount_LoveAndLit;
        ClassCount_Humanities = gameSaveData.ClassCount_Humanities;
        ClassCount_Entrepreneurship = gameSaveData.ClassCount_Entrepreneurship;
        ClassCount_FoodScience = gameSaveData.ClassCount_FoodScience;

        CurrentLocation = ParseLocationType(gameSaveData.Player_CurrentLocation);
        NextLocation = ParseLocationType(gameSaveData.Player_NextLocation);
        PreviousLocation = ParseLocationType(gameSaveData.Player_PreviousLocation);
    }

    public void addMoney(int value)
    {
        //Debug.Log($"���G{value}");
        Money = Mathf.Max(0, Money + value); 
        OnAddPlayerMoney?.Invoke(value);
    }

    public void add_SP(int value)
    {
        //Debug.Log($"SP�G{value}");
        SP = Mathf.Clamp(SP + value, 0, MaxSP); 
        OnAddPlayerSP?.Invoke(value);
    }
    public void addMaxSp(int value)
    {
        MaxSP += value;
        if (MaxSP >= 24)
        {
            MaxSP = 24;
        }
        else if(MaxSP <= 5)
        {
            MaxSP = 5;
        }
        HomePageUIManagr.Instance.UpdateHomePageUI();
    }
    public void add_CP(int value)
    {
        //Debug.Log($"CP�G{value}");
        CP = Mathf.Clamp(CP + value, 0, MaxCP);
        HomePageUIManagr.Instance.UpdateHomePageUI();
    }


    // 摸魚被懲罰機率：base 80%，每修 1 次創業概論 -5%，最低 10%
    public int GetSlackingPenaltyChance()     => Mathf.Clamp(80  - ClassCount_Entrepreneurship * 5, 10, 100);
    // 認真上班獲獎機率：base 5%，每修 1 次創業概論 +2%，最高 30%
    public int GetWorkHardBonusChance()       => Mathf.Clamp(5   + ClassCount_Entrepreneurship * 2, 0,  30);
    // 認真加班獲獎機率：base 0%，每修 1 次創業概論 +2%，最高 30%
    public int GetOvertimeBonusChance()       => Mathf.Clamp(0   + ClassCount_Entrepreneurship * 2, 0,  30);
    // 遲到被懲罰機率：base 100%，每修 1 次創業概論 -5%，最低 20%
    public int GetLatePenaltyChance()         => Mathf.Clamp(100 - ClassCount_Entrepreneurship * 5, 20, 100);
    // 聊天好感加成：每 5 次愛情與文學 +1
    public int GetChatFavBonus()              => ClassCount_LoveAndLit / 5;
    // 料理難度降低：每修 1 次食品科學 -1 難度
    public int GetCookingDifficultyReduction() => ClassCount_FoodScience;

    public override void UpdateCharactorOnNewDay()
    {
        if (FiredPenaltyDays > 0)
        {
            FiredPenaltyDays--;
        }
    }
}