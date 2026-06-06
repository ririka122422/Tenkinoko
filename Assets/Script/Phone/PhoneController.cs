using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class PhoneController : MonoBehaviour
{
    public static PhoneController Instance;

    public Animator PhoneAnimator;

    public GameObject RootCanvas;
    public Image LockPhone;

    public Button Button_OpenPhone;
    public Button Button_ClosePhone;
    public GameObject Panel_PhoneScene;
    public GameObject PhoneObj;
    
    public Button Callender;
    public Button MissionUI;
    public Button Inventory;
    public Button Achievement;
    public Button CharactorsInfo;

    private Phone_MissionUI missionUI;
    private CallenderPanelManager callenderUI;
    private InventoryUI_Manager inventoryUI;
    private CharactorInfoPanel CharactorInfoUI;
    private Phone_AchievementUI achievementUI;

    [Header("Notification Settings")]
    [SerializeField] GameObject MessagePanel;
    [SerializeField] TMP_Text MessageText;
    [SerializeField] CanvasGroup MessageCanvasGroup; // 用於控制淡入淡出

    private Coroutine currentNotificationCoroutine; // 記錄當前的通知協程
    private Check Check = new Check();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    public void Initilize()
    {
        missionUI = GetComponent<Phone_MissionUI>();
        callenderUI = GetComponent<CallenderPanelManager>();
        inventoryUI = GetComponent<InventoryUI_Manager>();
        CharactorInfoUI = GetComponent<CharactorInfoPanel>();
        achievementUI = GetComponent<Phone_AchievementUI>();

        Button_OpenPhone.onClick.AddListener(OnclickOpenPhone);
        Button_ClosePhone.onClick.AddListener(OnclickClosePhone);

        MissionUI.onClick.AddListener(() => OpenPanel(PhonePanelType.Mission));
        Callender.onClick.AddListener(() => OpenPanel(PhonePanelType.Callender));
        Inventory.onClick.AddListener(() => OpenPanel(PhonePanelType.Inventory));
        Achievement.onClick.AddListener(() => OpenPanel(PhonePanelType.Achievement));
        CharactorsInfo.onClick.AddListener(() => OpenPanel(PhonePanelType.CharactorsInfo));

        // 確保一開始通知面板是隱藏且透明的
        if (MessagePanel != null) MessagePanel.SetActive(false);
        if (MessageCanvasGroup != null) MessageCanvasGroup.alpha = 0f;

        StartCoroutine(ClosePhone());
        HidePhone();
    }

    private void Start()
    {
        //GameController.Instance.OnTimePassed += OnClockShowDayType;
    }
    private void OnClockShowDayType(int passingHours, int oldHour)
    {
        DayType dayType = WeakDaysManager.Instance.TodayDayType;
        string message = "";

        switch (dayType)
        {
            case DayType.SchoolDay:
                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 8))
                {
                    message = "今天是上課日，10點前要記得上學喔！";
                    ShowNotification(message);
                }

                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 11))//10點是緩衝
                {
                    if (Player.Instance.CurrentLocation != LocationType.School)
                    {
                        message = "翹課警告！";
                    }
                    ShowNotification(message);
                }
                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 15))//14點是緩衝
                {
                    if (Player.Instance.CurrentLocation != LocationType.School)
                    {
                        message = "翹課警告！";
                    }
                    ShowNotification(message);
                }
                break;


            case DayType.WorkDay:
                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 8))
                {
                    message = "今天要上班日，9點前要記得去公司喔！";
                    ShowNotification(message);
                }

                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 11))//10點是緩衝
                {
                    if (Player.Instance.CurrentLocation != LocationType.School)
                    {
                        message = "翹班警告！";
                    }
                    ShowNotification(message);
                }
                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 15))//14點是緩衝
                {
                    if (Player.Instance.CurrentLocation != LocationType.School)
                    {
                        message = "翹班警告！";
                    }
                    ShowNotification(message);
                }
                break;
            case DayType.FreeDay:
                if (TimeFlowSystem.Instance.HasPassedSpecificHour(oldHour, passingHours, 8))
                {
                    message = "今天放假，做自己想做的事吧！";
                    ShowNotification(message);
                };
                break;
            default:
                break;
        }

        
    }
    private void OnclickOpenPhone()
    {
        StartCoroutine(OpenPhone());
    }
    private void OnclickClosePhone()
    {
        StartCoroutine(ClosePhone());
    }
    public void ShowPhone()
    {
        RootCanvas.SetActive(true);
        PhoneObj.SetActive(true);
    }
    public void HidePhone()
    {
        RootCanvas.SetActive(false);
    }
    public IEnumerator OpenPhone()
    {
        Button_OpenPhone.gameObject.SetActive(false);
        Button_ClosePhone.gameObject.SetActive(true);
        Panel_PhoneScene.SetActive(true);

        PhoneAnimator.SetBool("isOpen",true);
        CameraSetting.Instance.SetBlurTo(20f, 0.2f);
        yield return new WaitForSeconds(0.3f);
        LockPhone.gameObject.SetActive(false);

    }
    public IEnumerator ClosePhone()
    {
        Button_OpenPhone.gameObject.SetActive(true);
        Button_ClosePhone.gameObject.SetActive(false);

        LockPhone.gameObject.SetActive(true);
        CameraSetting.Instance.SetBlurTo(0f, 0.2f);
        yield return new WaitForSeconds(0.1f);
        PhoneAnimator.SetBool("isOpen", false);
        yield return new WaitForSeconds(0.3f);
        Panel_PhoneScene.SetActive(false);

        //missionUI.Close();
    }

    public void OpenPanel(PhonePanelType phonePanelType)
    {
        CloseAllPhonePanel();
        switch (phonePanelType)
        {
            case PhonePanelType.Callender:
                callenderUI.ShowCallender();
                break;

            case PhonePanelType.Mission:
                missionUI.ShowMissionPanel();
                break;

            case PhonePanelType.Inventory:
                inventoryUI.ShowPanel();
                break;

            case PhonePanelType.Achievement:
                achievementUI.Show();
                break;

            case PhonePanelType.CharactorsInfo:
                CharactorInfoUI.ShowCharactorInfo(CharactorName.Hina); 
                break;
        }
    }
    public void CloseAllPhonePanel()
    {
        missionUI.Close();
        callenderUI.ClosePanel();
        inventoryUI.ClosePanel();
        CharactorInfoUI.ClosePanel();
        achievementUI.Close();
    }
    /// <summary>
    /// 顯示手機通知
    /// </summary>
    /// <param name="message">通知內容</param>
    /// <param name="clip">通知音效 (可為null)</param>
    /// <param name="duration">顯示時長</param>
    public void ShowNotification(string message, float duration = 5, string sfxName = "Sfx_Pop")
    {
        // 如果當前有正在執行的通知協程，立刻停止它，達成「覆蓋」效果
        if (currentNotificationCoroutine != null)
        {
            StopCoroutine(currentNotificationCoroutine);
        }

        // 開啟新的通知協程
        currentNotificationCoroutine = StartCoroutine(NotificationRoutine(message, duration, sfxName));
    }

    private IEnumerator NotificationRoutine(string message, float duration, string sfxName)
    {
        // 1. 初始化設定
        MessagePanel.SetActive(true);
        MessageText.text = message;

        AudioManager.Instance.PlaySFX(sfxName);

        // 3. 淡入效果 (Fade In)
        float fadeDuration = 0.3f; // 淡入淡出所需時間，可依需求調整
        float time = 0;

        // 如果原本不是完全透明，就從當前透明度開始淡入（讓連續彈出看起來更滑順）
        float startAlpha = MessageCanvasGroup.alpha;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            MessageCanvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, time / fadeDuration);
            yield return null;
        }
        MessageCanvasGroup.alpha = 1f;

        // 4. 等待顯示時長
        yield return new WaitForSeconds(duration);

        // 5. 淡出效果 (Fade Out)
        time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            MessageCanvasGroup.alpha = Mathf.Lerp(1f, 0f, time / fadeDuration);
            yield return null;
        }
        MessageCanvasGroup.alpha = 0f;

        // 6. 收尾
        MessagePanel.SetActive(false);
        currentNotificationCoroutine = null;
    }
}

public enum PhonePanelType
{
    Callender,
    Mission,
    Inventory,
    Achievement,
    CharactorsInfo,
    None
}