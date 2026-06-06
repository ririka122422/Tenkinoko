using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

public class MakeFood : DailyEvent
{
    public int CostHour = 1;

    public MakeFood() : base("做飯", "為霏那做一頓美味的餐點", EventIcon.addSp, EventKey.MakeFood) { }
    public override string EventDescription
    {
        get
        {
            if (Check.isCurrentDayTime(DayTime.Midnight))
                return "時間太晚了";
            else
                return "為霏那做一頓美味的餐點";
        }
    }
    protected override bool CanOptionInteractable()
    {
        if (Check.isCurrentDayTime(DayTime.Midnight))
        {
            return false;
        }
        return true;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        bool isFinished = false;
        bool isCanceled = false;

        CookingResult CookingResult = CookingResult.Cancel;

        // 呼叫料理小遊戲的 UI，並傳入 Callback
        // 假設 CookingGameController 掛載在某個 Canvas 下且為單例或透過 UIManager 呼叫
        CookingGameController.Instance.StartCookingGame(EventName, (result) =>
        {
            if (result == CookingResult.Cancel)
            {
                isCanceled = true; // 玩家取消，不扣時間
            }
            else
            {
                CookingResult = result;
                isFinished = true;
            }
        });

        // 等待直到玩家完成或取消小遊戲
        yield return new WaitUntil(() => isFinished || isCanceled);


        // 如果是正常完成，才扣除時數
        if (isFinished)
        {
            DailyEventAnimationType animType = DailyEventAnimationType.Hina_Cheer;

            // 依據結果增加霏那的好感度 (請替換為你實際的好感度系統程式碼)
            switch (CookingResult)
            {
                case CookingResult.Great:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "霏那非常開心！好感度大幅上升！")
                    );
                    Hina.Instance.addHinaFavorability(5);
                    Hina.Instance.AddHinaSp(5);
                    yield return GameController.Instance.ImproveHinaMood();
                    animType = DailyEventAnimationType.Hina_Eat;
                    break;
                case CookingResult.Good:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "霏那覺得還不錯！好感度上升。")
                    );
                    Hina.Instance.addHinaFavorability(2);
                    Hina.Instance.AddHinaSp(5);
                    yield return GameController.Instance.ImproveHinaMood();
                    animType = DailyEventAnimationType.Hina_Good;
                    break;
                case CookingResult.Bad:
                    yield return GameController.Instance.PlayDynamicDialog(
                        $"{EventName}",
                        new DynamicDialogLine("OS", "霏那覺得很噁心，完全沒有吃...\n好感度下降。")
                    );
                    Hina.Instance.addHinaFavorability(-3);
                    Hina.Instance.AddHinaSp(0);
                    yield return GameController.Instance.WorsenHinaMood();
                    animType = DailyEventAnimationType.Hina_Shock;
                    break;
                default:
                    break;
            }
            yield return GameController.Instance.PassingHour(CostHour, true, "做飯", animType);

            // 套用食材的特殊效果（如 TriggerBadEnding）
            var ingredient = CookingGameController.Instance.LastSelectedIngredient;
            if (ingredient != null)
            {
                bool triggerEnding = false;
                EndingType endingToTrigger = EndingType.None;
                foreach (var effect in ingredient.foodEffects)
                {
                    if (effect.effectType == FoodEffectType.TriggerBadEnding &&
                        UnityEngine.Random.Range(0, 100) < 20)
                    {
                        triggerEnding = true;
                        endingToTrigger = effect.endingType;
                        break;
                    }
                }
                if (triggerEnding)
                    yield return EndingManager.Instance.TriggerEndingCoroutine(endingToTrigger);
            }
        }
        else
        {
            Debug.Log("料理取消，不消耗時數。");
        }
    }
}

// ==========================================
// 給霏那吃食物/飲料（單一食物的執行邏輯）
// ==========================================
public class GiveFoodOption : DailyEvent
{
    private ItemData foodItem;

    public GiveFoodOption(ItemData item) : base(item.itemName, item.description ?? "", EventIcon.addHinaLove, EventKey.None)
    {
        foodItem = item;
    }

    protected override IEnumerator OnExecuteEffect()
    {
        InventoryManager.Instance.RemoveItem(foodItem, 1);

        string actionWord = foodItem.itemType == ItemType.Drink ? "喝了" : "吃了";

        yield return GameController.Instance.PlayDynamicDialog(
            EventName,
            new DynamicDialogLine("OS", $"你把 {foodItem.itemName} 遞給了霏那。"),
            new DynamicDialogLine("霏那", $"{actionWord}..."),
            new DynamicDialogLine("OS", $"霏那{actionWord} {foodItem.itemName}。")
        );

        bool triggerEnding = false;
        EndingType endingToTrigger = EndingType.Bad_ThreeColorBeans;

        foreach (var effect in foodItem.foodEffects)
        {
            switch (effect.effectType)
            {
                case FoodEffectType.AddFavorability:
                    Hina.Instance.addHinaFavorability(effect.value);
                    string favMsg = effect.value >= 0
                        ? $"霏那看起來很開心！"
                        : $"霏那皺起了眉頭...";
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", favMsg));
                    break;

                case FoodEffectType.AddHinaAbility:
                    Hina.Instance.AddHinaAbilityValues(effect.value);
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", $"霏那感覺精力充沛！能力值 +{effect.value}。"));
                    break;

                case FoodEffectType.ImproveMood:
                    yield return GameController.Instance.ImproveHinaMood();
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", "霏那的心情似乎變好了！"));
                    break;

                case FoodEffectType.WorsenMood:
                    yield return GameController.Instance.WorsenHinaMood();
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", "霏那皺著臉，似乎不太喜歡..."));
                    break;

                case FoodEffectType.AddHinaSp:
                    Hina.Instance.AddHinaSp(effect.value);
                    string spMsg = effect.value >= 0
                        ? $"霏那恢復了一些精力！"
                        : $"霏那感覺有些不舒服...";
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", spMsg));
                    break;

                case FoodEffectType.TriggerBadEnding:
                    if (UnityEngine.Random.Range(0, 100) < 50)
                    {
                        triggerEnding = true;
                        endingToTrigger = effect.endingType;
                    }
                    break;
            }
        }

        DailyEventAnimationType animType = foodItem.itemType == ItemType.Drink
            ? DailyEventAnimationType.Hina_Drink
            : DailyEventAnimationType.Hina_Eat;

        yield return GameController.Instance.PassingHour(1, true, EventName, animType);

        if (triggerEnding)
        {
            yield return EndingManager.Instance.TriggerEndingCoroutine(endingToTrigger);
        }
    }
}

// ==========================================
// 給霏那吃東西（選單入口，列出背包裡的 Food/Drink）
// ==========================================
public class GiveFoodToHina : DailyEvent
{
    public GiveFoodToHina() : base("給霏那吃東西", "給霏那吃點心或飲料", EventIcon.addHinaLove, EventKey.None) { }

    public override string EventDescription
    {
        get
        {
            if (Hina.Instance.currentHomeState == HinaHomeState.sleep)
                return "霏那在睡覺...";
            if (!HasFoodInInventory())
                return "沒有可以給霏那的食物或飲料";
            return "給霏那吃點心或飲料";
        }
    }

    protected override bool CanOptionInteractable()
    {
        return Hina.Instance.CurrentLocation == LocationType.Home &&
               Hina.Instance.currentHomeState != HinaHomeState.sleep &&
               HasFoodInInventory();
    }

    private bool HasFoodInInventory()
    {
        var food = InventoryManager.Instance.GetItemsByType(ItemType.Food);
        var drink = InventoryManager.Instance.GetItemsByType(ItemType.Drink);
        return (food != null && food.Count > 0) || (drink != null && drink.Count > 0);
    }

    protected override IEnumerator OnExecuteEffect()
    {
        ItemData selectedFood = null;
        bool isDone = false;

        CookingGameController.Instance.StartFeedingGame(
            EventName,
            (item) => { selectedFood = item; isDone = true; }
        );

        yield return new WaitUntil(() => isDone);

        if (selectedFood == null) yield break; // 玩家取消

        // 物品已由 CookingGameController.FeedModeConfirmRoutine 移除，這裡只套用效果
        bool triggerEnding = false;
        EndingType endingToTrigger = EndingType.Bad_ThreeColorBeans;

        foreach (var effect in selectedFood.foodEffects)
        {
            switch (effect.effectType)
            {
                case FoodEffectType.AddFavorability:
                    Hina.Instance.addHinaFavorability(effect.value);
                    string favMsg = effect.value >= 0
                        ? $"霏那看起來很開心！好感度 +{effect.value}。"
                        : $"霏那皺起了眉頭...好感度 {effect.value}。";
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", favMsg));
                    break;

                case FoodEffectType.AddHinaAbility:
                    Hina.Instance.AddHinaAbilityValues(effect.value);
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", $"霏那感覺精力充沛！能力值 +{effect.value}。"));
                    break;

                case FoodEffectType.ImproveMood:
                    yield return GameController.Instance.ImproveHinaMood();
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", "霏那的心情似乎變好了！"));
                    break;

                case FoodEffectType.WorsenMood:
                    yield return GameController.Instance.WorsenHinaMood();
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", "霏那皺著臉，似乎不太喜歡..."));
                    break;

                case FoodEffectType.AddHinaSp:
                    Hina.Instance.AddHinaSp(effect.value);
                    string spMsg = effect.value >= 0
                        ? $"霏那恢復了一些精力！體力 +{effect.value}。"
                        : $"霏那感覺有些不舒服...體力 {effect.value}。";
                    yield return GameController.Instance.PlayDynamicDialog(EventName,
                        new DynamicDialogLine("OS", spMsg));
                    break;

                case FoodEffectType.TriggerBadEnding:
                    if (UnityEngine.Random.Range(0, 100) < 10)
                    {
                        triggerEnding = true;
                        endingToTrigger = effect.endingType;
                    }
                    break;
            }
        }

        DailyEventAnimationType animType = selectedFood.itemType == ItemType.Drink
            ? DailyEventAnimationType.Hina_Drink
            : DailyEventAnimationType.Hina_Eat;

        yield return GameController.Instance.PassingHour(1, true, EventName, animType);

        if (triggerEnding)
            yield return EndingManager.Instance.TriggerEndingCoroutine(endingToTrigger);
    }
}
