using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CookingResult
{
    Cancel,
    Bad,
    Good,
    Great
}

public enum CookingGameMode
{
    Normal,       // 正常遊玩，根據玩家實力決定
    ForceBad,     // 劇情強制失敗 (焦黑)
    ForceGood,    // 劇情強制普通
    ForceGreat    // 劇情強制完美
}

public enum CookingPanelMode
{
    Cook,   // 料理模式：選食材 → 小遊戲 → 結算
    Feed,   // 餵食模式：選食物/飲料 → 直接跳結算
}

public class CookingGameController : MonoBehaviour
{
    public static CookingGameController Instance;

    [Header("UI 總控制面板")]
    public GameObject RootPanel;
    public RectTransform mainPanel;
    public float slideDuration = 0.5f;

    [Header("畫面定位點 (請確保這三個都有拖曳進來)")]
    public RectTransform prepAnchor;
    public RectTransform cookAnchor;
    public RectTransform resultAnchor;

    [Header("第一階段：食材準備區")]
    public Transform ingredientListContainer;
    public GameObject ingredientSlotPrefab;
    public Image potSelectedImage;
    public Button startCookButton;
    public Button cancelCookButton;

    [Header("第二階段：小遊戲前置與倒數")]
    public Button cookPotButton;
    public TextMeshProUGUI instructionText;

    [Header("第二階段：Slider 小遊戲區")]
    public Image potCookingImage;
    public Slider cookingSlider;
    public RectTransform goodZoneUI;
    public RectTransform greatZoneUI;

    [Header("指針上升速度與熟練度設定")]
    public float pointerSpeed = 1.2f; // 調整指針上升速度
    [Range(1f, 3f)] public float cookingProficiency = 1.0f;

    [Header("固定判定區間設定 (比例 0~1)")]
    [Range(0.1f, 0.5f)] public float goodZoneWidth = 0.25f;
    [Range(0.02f, 0.1f)] public float baseGreatZoneWidth = 0.08f;

    [Header("第一階段：選中物品資訊顯示 (可選)")]
    public TextMeshProUGUI selectedItemDescriptionText; // 選中物品的描述文字
    public TextMeshProUGUI difficultyDisplayText;       // 難度星級顯示
    public TextMeshProUGUI startCookButtonText;         // 確認按鈕文字 (Cook="開始料理", Feed="確認")

    [Header("第三階段：結算區 (沉浸式序列)")]
    public TextMeshProUGUI resultText;
    public Image hinaPortraitImage;
    public Image cookedFoodResultImage;

    [Header("立繪表情資源")]
    public Sprite hinaPortraitGreat;
    public Sprite hinaPortraitGood;
    public Sprite hinaPortraitBad;

    [Header("食物成品圖片資源")]
    public Sprite foodGreatResultSprite;
    public Sprite foodGoodResultSprite;
    public Sprite foodBadResultSprite;

    // 內部變數
    private Action<CookingResult> onGameEndCallback;
    private Action<ItemData> onFeedGameEndCallback;
    private ItemData currentSelectedIngredient = null;
    private List<GameObject> spawnedIngredientUI = new List<GameObject>();

    public ItemData LastSelectedIngredient => currentSelectedIngredient;

    private bool isPotClickedForStart = false;
    private CookingResult finalResultToReturn;
    private CookingGameMode currentGameMode = CookingGameMode.Normal;
    private CookingPanelMode currentPanelMode = CookingPanelMode.Cook;

    // 記錄每次隨機產生的目標位置
    private float currentTargetPosition = 0.5f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        RootPanel.SetActive(false);
    }

    void Start()
    {
        startCookButton.onClick.AddListener(StartConfirmAndSlideRoutine);
        cancelCookButton.onClick.AddListener(CancelGame);
    }

    public void StartCookingGame(string CallerName, Action<CookingResult> callback, CookingGameMode mode = CookingGameMode.Normal, bool canCancel = true)
    {
        onGameEndCallback = callback;
        onFeedGameEndCallback = null;
        currentGameMode = mode;
        currentPanelMode = CookingPanelMode.Cook;

        SetupPanel(canCancel);
        if (startCookButtonText != null) startCookButtonText.text = "開始料理";

        RefreshIngredientList(CookingPanelMode.Cook);
        StartCoroutine(StartCookingGameRoutine());
    }

    public void StartFeedingGame(string CallerName, Action<ItemData> callback, bool canCancel = true)
    {
        onFeedGameEndCallback = callback;
        onGameEndCallback = null;
        currentGameMode = CookingGameMode.Normal;
        currentPanelMode = CookingPanelMode.Feed;

        SetupPanel(canCancel);
        if (startCookButtonText != null) startCookButtonText.text = "確認";

        RefreshIngredientList(CookingPanelMode.Feed);
        StartCoroutine(StartCookingGameRoutine());
    }

    private void SetupPanel(bool canCancel)
    {
        RootPanel.SetActive(true);
        currentSelectedIngredient = null;
        potSelectedImage.gameObject.SetActive(false);
        startCookButton.interactable = false;
        cookingSlider.value = 0f;

        if (cancelCookButton != null) cancelCookButton.gameObject.SetActive(canCancel);
        if (resultText != null) resultText.gameObject.SetActive(false);
        if (hinaPortraitImage != null) hinaPortraitImage.gameObject.SetActive(false);
        if (cookedFoodResultImage != null) cookedFoodResultImage.gameObject.SetActive(false);
        if (instructionText != null) instructionText.gameObject.SetActive(false);
        if (difficultyDisplayText != null) difficultyDisplayText.gameObject.SetActive(false);
        if (selectedItemDescriptionText != null) selectedItemDescriptionText.gameObject.SetActive(false);
        CameraSetting.Instance.SetBlurTo(15, 0.5f);
    }

    private IEnumerator StartCookingGameRoutine()
    {
        yield return StartCoroutine(SlideToAnchorRoutine(prepAnchor));
    }

    private void RefreshIngredientList(CookingPanelMode panelMode)
    {
        foreach (var obj in spawnedIngredientUI) Destroy(obj);
        spawnedIngredientUI.Clear();

        List<InventorySlot> slots = new List<InventorySlot>();

        if (panelMode == CookingPanelMode.Cook)
        {
            slots = InventoryManager.Instance.GetItemsByType(ItemType.Ingredients) ?? slots;
        }
        else
        {
            var food = InventoryManager.Instance.GetItemsByType(ItemType.Food);
            var drink = InventoryManager.Instance.GetItemsByType(ItemType.Drink);
            if (food != null) slots.AddRange(food);
            if (drink != null) slots.AddRange(drink);
        }

        foreach (var slot in slots)
        {
            GameObject newSlotObj = Instantiate(ingredientSlotPrefab, ingredientListContainer);
            IngredientSlotUI slotUI = newSlotObj.GetComponent<IngredientSlotUI>();
            slotUI.SetupSlot(slot);
            spawnedIngredientUI.Add(newSlotObj);
        }
    }

    public void SelectIngredient(ItemData item)
    {
        currentSelectedIngredient = item;
        potSelectedImage.sprite = item.icon;
        potSelectedImage.gameObject.SetActive(true);
        startCookButton.interactable = true;

        if (selectedItemDescriptionText != null)
        {
            bool hasDesc = !string.IsNullOrEmpty(item.description);
            selectedItemDescriptionText.text = hasDesc ? item.description : "";
            selectedItemDescriptionText.gameObject.SetActive(hasDesc);
        }

        if (difficultyDisplayText != null)
        {
            bool showDiff = currentPanelMode == CookingPanelMode.Cook && item.cookingDifficulty > 0;
            difficultyDisplayText.text = $"難度 {GetDifficultyStars(item.cookingDifficulty)}";
            difficultyDisplayText.gameObject.SetActive(showDiff);
        }
    }

    private void StartConfirmAndSlideRoutine()
    {
        if (currentPanelMode == CookingPanelMode.Feed)
            StartCoroutine(FeedModeConfirmRoutine());
        else
            StartCoroutine(ConfirmAndStartMiniGameRoutine());
    }
    private float GetGoodZoneWidth(int difficulty)
    {
        // difficulty 0 → 0.40, difficulty 5 → 0.05
        return Mathf.Lerp(0.40f, 0.05f, difficulty / 5f);
    }

    private string GetDifficultyStars(int difficulty)
    {
        return new string('★', difficulty) + new string('☆', 5 - difficulty);
    }

    private IEnumerator ConfirmAndStartMiniGameRoutine()
    {
        InventoryManager.Instance.RemoveItem(currentSelectedIngredient, 1);

        potCookingImage.sprite = potSelectedImage.sprite;
        yield return StartCoroutine(SlideToAnchorRoutine(cookAnchor));

        // 每次遊戲隨機生成目標區間位置 (0.15 ~ 0.85 之間)
        currentTargetPosition = UnityEngine.Random.Range(0.15f, 0.85f);

        int difficulty = currentSelectedIngredient != null ? currentSelectedIngredient.cookingDifficulty : 0;
        int diffReduction = (Player.Instance != null) ? Player.Instance.GetCookingDifficultyReduction() : 0;
        difficulty = Mathf.Max(0, difficulty - diffReduction);
        float currentGoodZoneWidth = GetGoodZoneWidth(difficulty);
        float actualGreatWidth = Mathf.Min(currentGoodZoneWidth * 0.35f * cookingProficiency, currentGoodZoneWidth);
        UpdateZoneVisuals(currentTargetPosition, currentGoodZoneWidth, actualGreatWidth);

        if (difficultyDisplayText != null)
        {
            difficultyDisplayText.text = $"難度 {GetDifficultyStars(difficulty)}";
            difficultyDisplayText.gameObject.SetActive(true);
        }

        isPotClickedForStart = false;
        cookPotButton.interactable = true;
        cookPotButton.onClick.RemoveAllListeners();
        cookPotButton.onClick.AddListener(() => isPotClickedForStart = true);

        if (instructionText != null)
        {
            instructionText.text = "點擊鍋子後開始";
            instructionText.gameObject.SetActive(true);
        }

        // 等待玩家點擊鍋子
        yield return new WaitUntil(() => isPotClickedForStart);
        cookPotButton.interactable = false;

        // --- 略過倒數，直接顯示玩法提示並進入遊戲 ---
        if (instructionText != null)
        {
            instructionText.text = "<size=120%>長按使游標上升\n放開來決定結果！</size>";
        }

        // 立刻啟動烹飪小遊戲
        StartCoroutine(CookingRoutine(actualGreatWidth, currentGoodZoneWidth));
    }

    private IEnumerator FeedModeConfirmRoutine()
    {
        ItemData food = currentSelectedIngredient;
        InventoryManager.Instance.RemoveItem(food, 1);

        string actionWord = food.itemType == ItemType.Drink ? "喝了" : "吃了";
        string resultMsg = $"霏那{actionWord} {food.itemName}。";

        Sprite hinaSprite = DetermineHinaPortraitForFood(food);

        if (resultAnchor != null)
            yield return StartCoroutine(SlideToAnchorRoutine(resultAnchor));

        yield return new WaitForSeconds(0.3f);
        if (resultText != null)
        {
            resultText.text = resultMsg;
            resultText.color = Color.white;
            yield return StartCoroutine(FadeInGraphic(resultText, 0.8f));
        }

        yield return new WaitForSeconds(0.3f);
        if (Hina.Instance.currentHomeState != HinaHomeState.sleep)
        {
            if (hinaPortraitImage != null && hinaSprite != null)
            {
                hinaPortraitImage.sprite = hinaSprite;
                yield return StartCoroutine(FadeInGraphic(hinaPortraitImage, 0.8f));
            }
            yield return new WaitForSeconds(0.3f);
        }

        if (cookedFoodResultImage != null && food.icon != null)
        {
            cookedFoodResultImage.sprite = food.icon;
            yield return StartCoroutine(FadeInGraphic(cookedFoodResultImage, 1.0f));
        }

        yield return new WaitForSeconds(1.0f);

        CameraSetting.Instance.SetBlurTo(0, 0.5f);
        RootPanel.SetActive(false);
        onFeedGameEndCallback?.Invoke(food);
    }

    private Sprite DetermineHinaPortraitForFood(ItemData item)
    {
        int netFav = 0;
        bool hasMoodImprove = false;
        bool hasMoodWorsen = false;

        foreach (var effect in item.foodEffects)
        {
            if (effect.effectType == FoodEffectType.AddFavorability) netFav += effect.value;
            if (effect.effectType == FoodEffectType.ImproveMood) hasMoodImprove = true;
            if (effect.effectType == FoodEffectType.WorsenMood) hasMoodWorsen = true;
        }

        if (netFav > 0 || hasMoodImprove) return hinaPortraitGreat;
        if (netFav < 0 || hasMoodWorsen) return hinaPortraitBad;
        return hinaPortraitGood;
    }

    private void CancelGame()
    {
        RootPanel.SetActive(false);
        CameraSetting.Instance.SetBlurTo(0, 0.5f);
        if (currentPanelMode == CookingPanelMode.Feed)
            onFeedGameEndCallback?.Invoke(null);
        else
            onGameEndCallback?.Invoke(CookingResult.Cancel);
    }

    private IEnumerator CookingRoutine(float actualGreatWidth, float currentGoodZoneWidth)
    {
        cookingSlider.value = 0f;
        bool hasStartedHolding = false;
        bool hasReleased = false;

        // --- 改動 2：長按與放開判定 ---

        // 階段A：等待玩家開始按下
        while (!hasStartedHolding)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                hasStartedHolding = true;
            }
            yield return null;
        }

        // 階段B：玩家按住時滑桿上升，放開即結算
        while (!hasReleased)
        {
            if (Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space))
            {
                cookingSlider.value += pointerSpeed * Time.deltaTime;

                // 如果滑桿滿了，自動當作放開處理
                if (cookingSlider.value >= 1f)
                {
                    cookingSlider.value = 1f;
                    hasReleased = true;
                }
            }
            else
            {
                // 玩家放開按鍵，結束遊戲
                hasReleased = true;
            }
            yield return null;
        }

        if (instructionText != null) instructionText.gameObject.SetActive(false);
        if (difficultyDisplayText != null) difficultyDisplayText.gameObject.SetActive(false);

        yield return StartCoroutine(DetermineResultRoutine(actualGreatWidth, currentGoodZoneWidth));
    }

    private void UpdateZoneVisuals(float centerPos, float goodWidth, float greatWidth)
    {
        goodZoneUI.anchorMin = new Vector2(centerPos - (goodWidth / 2f), 0);
        goodZoneUI.anchorMax = new Vector2(centerPos + (goodWidth / 2f), 1);
        goodZoneUI.offsetMin = Vector2.zero;
        goodZoneUI.offsetMax = Vector2.zero;

        greatZoneUI.anchorMin = new Vector2(centerPos - (greatWidth / 2f), 0);
        greatZoneUI.anchorMax = new Vector2(centerPos + (greatWidth / 2f), 1);
        greatZoneUI.offsetMin = Vector2.zero;
        greatZoneUI.offsetMax = Vector2.zero;
    }

    private IEnumerator DetermineResultRoutine(float actualGreatWidth, float currentGoodZoneWidth)
    {
        CookingResult finalResult = CookingResult.Bad;

        if (currentGameMode == CookingGameMode.Normal)
        {
            float distance = Mathf.Abs(cookingSlider.value - currentTargetPosition);

            if (distance <= actualGreatWidth / 2f)
            {
                finalResult = CookingResult.Great;
            }
            else if (distance <= currentGoodZoneWidth / 2f)
            {
                finalResult = CookingResult.Good;
            }
            else
            {
                finalResult = CookingResult.Bad;
            }
        }
        else
        {
            // 強制模式：覆寫最終結果
            if (currentGameMode == CookingGameMode.ForceGreat) finalResult = CookingResult.Great;
            else if (currentGameMode == CookingGameMode.ForceGood) finalResult = CookingResult.Good;
            else if (currentGameMode == CookingGameMode.ForceBad) finalResult = CookingResult.Bad;
        }

        Sprite finalHinaSprite = hinaPortraitGood;
        Sprite finalFoodSprite = foodGoodResultSprite;
        string resultMsg = "...";
        Color msgColor = Color.white;

        switch (finalResult)
        {
            case CookingResult.Great:
                finalHinaSprite = hinaPortraitGreat;
                finalFoodSprite = foodGreatResultSprite;
                resultMsg = "完美！這道菜香氣四溢！";
                msgColor = Color.yellow;
                break;
            case CookingResult.Good:
                finalHinaSprite = hinaPortraitGood;
                finalFoodSprite = foodGoodResultSprite;
                resultMsg = "還不錯，看起來挺好吃的。";
                msgColor = Color.white;
                break;
            case CookingResult.Bad:
                finalHinaSprite = hinaPortraitBad;
                finalFoodSprite = foodBadResultSprite;
                resultMsg = "焦了...這真的能吃嗎？";
                msgColor = Color.gray;
                break;
        }

        if (resultAnchor != null)
        {
            yield return StartCoroutine(SlideToAnchorRoutine(resultAnchor));
        }

        yield return new WaitForSeconds(0.3f);
        if (resultText != null)
        {
            resultText.text = resultMsg;
            resultText.color = msgColor;
            yield return StartCoroutine(FadeInGraphic(resultText, 0.8f));
        }

        yield return new WaitForSeconds(0.3f);

        if (Hina.Instance.currentHomeState != HinaHomeState.sleep)
        {
            if (hinaPortraitImage != null && finalHinaSprite != null)
            {
                hinaPortraitImage.sprite = finalHinaSprite;
                yield return StartCoroutine(FadeInGraphic(hinaPortraitImage, 0.8f));
            }
            yield return new WaitForSeconds(0.3f);
        }

        if (cookedFoodResultImage != null && finalFoodSprite != null)
        {
            cookedFoodResultImage.sprite = finalFoodSprite;
            yield return StartCoroutine(FadeInGraphic(cookedFoodResultImage, 1.0f));
        }

        yield return new WaitForSeconds(1.0f);

        CameraSetting.Instance.SetBlurTo(0, 0.5f);

        finalResultToReturn = finalResult;
        EndGameAndReturn();
    }

    private IEnumerator FadeInGraphic(Graphic graphic, float duration)
    {
        if (graphic == null) yield break;

        graphic.gameObject.SetActive(true);

        Color color = graphic.color;
        color.a = 0f;
        graphic.color = color;

        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            color.a = Mathf.Lerp(0f, 1f, t);
            graphic.color = color;
            yield return null;
        }

        color.a = 1f;
        graphic.color = color;
    }

    private void EndGameAndReturn()
    {
        RootPanel.SetActive(false);
        onGameEndCallback?.Invoke(finalResultToReturn);
    }

    private IEnumerator SlideToAnchorRoutine(RectTransform targetAnchor)
    {
        Vector2 startPos = mainPanel.anchoredPosition;
        Vector2 endPos = -targetAnchor.anchoredPosition;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / slideDuration;
            mainPanel.anchoredPosition = Vector2.Lerp(startPos, endPos, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
    }
}