using UnityEngine;
using System.Collections.Generic;

public enum FoodEffectType
{
    AddFavorability,    // value 正=增加好感, 負=降低好感
    AddHinaAbility,     // value 正=增加能力值
    ImproveMood,        // 改善霏那情緒 (value 不使用)
    WorsenMood,         // 惡化霏那情緒 (value 不使用)
    AddHinaSp,          // value 正=增加體力, 負=減少體力
    TriggerBadEnding,   // 10% 機率觸發壞結局, 用 endingType 指定
}

[System.Serializable]
public struct FoodEffect
{
    public FoodEffectType effectType;
    public int value;              // 用於 AddFavorability, AddHinaAbility, AddHinaSp
    public EndingType endingType;  // 用於 TriggerBadEnding
}

// �w�q���~��������
public enum PurchaseLimitType
{
    Unlimited,  // �L����
    PerVisit,   // �C���y�X���� (���}�ө����m)
    Global      // ���쭭�� (��ӹC���s�ɤ��u��R N ��)
}

// �w�q���~�����T�|
public enum ItemType
{
    Consumable, // (�p�G�٦���L���ӫ~�i�O�d)
    Gift,       // §��
    KeyItem,    // ����D��
    Clothes,    // �A��
    Service,    // �A��
    Ingredients,// ����
    Food,       // ����
    Drink       // ����   
}

// ItemData ���e�O������

[CreateAssetMenu(fileName = "NewItem", menuName = "Shop/Item Data")]
public class ItemData : ScriptableObject
{
    public string id; // [���n] �����n�� ID �~��O�������ʶR����
    public string itemName;
    public Sprite icon;
    public int price;
    [TextArea] public string description;

    [Header("���~�ݩ�")]
    public ItemType itemType;

    [Header("�ʶR����]�w")]
    public PurchaseLimitType limitType = PurchaseLimitType.Unlimited;
    public int maxStock = 1; // �̤j�w�s�q (�Ҧp�G����u��R1���A�ΨC���y�X�u��R5��)

    [Header("料理設定")]
    [Range(0, 5)] public int cookingDifficulty = 0; // 0=最簡單(判定區40%), 5=最難(判定區5%)

    [Header("食物效果 (ItemType = Food / Drink 時有效)")]
    public List<FoodEffect> foodEffects = new List<FoodEffect>();
}