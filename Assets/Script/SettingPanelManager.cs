using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class SettingPanelManager : MonoBehaviour
{
    public static SettingPanelManager Instance;

    [Header("UI Components")]
    public GameObject RootPanel;
    public Animator Animator;
    [SerializeField] Button ExitSetting;
    [SerializeField] Button ResetDefaultSetting;

    [Header("Player Settings")]
    [SerializeField] TMP_InputField PlayerNameInput;

    [Header("Audio Settings")]
    [SerializeField] Slider BgmSlider;
    [SerializeField] Slider SfxSlider;
    [SerializeField] Slider EnvSlider; // �s�W�G���ҭ� Slider

    [SerializeField] TMP_Text BgmValueText;
    [SerializeField] TMP_Text SfxValueText;
    [SerializeField] TMP_Text EnvValueText; // �s�W�G���ҭ��ƭ����

    [Header("Typing Speed Settings")]
    [SerializeField] TMP_Text TextTypeSpeed;
    [SerializeField] TMP_Text DemoTypeSpeed;
    [SerializeField] Button IncreaseTextTypeSpeed;
    [SerializeField] Button DecreaseTextTypeSpeed;

    [Header("Safe Mode Settings")]
    [SerializeField] Button SafeModeBtn;
    [SerializeField] TMP_Text SafeModeStatusText;
    [Tooltip("安全模式開啟時的字體 Material")]
    [SerializeField] Material SafeMode_OnMaterial;
    [Tooltip("安全模式關閉時的字體 Material")]
    [SerializeField] Material SafeMode_OffMaterial;

    [Header("Data References")]
    public GameSetting_SO gameSetting;
    [SerializeField] private GameSetting_SO defaultGameSetting;

    // Audio Mixer �ѼƦW�� (�ݻP Unity AudioMixer �� Expose ���W�٤@�P)
    private const string BGM_PARAM = "BgmMaster_Volume";
    private const string SFX_PARAM = "SfxMaster_Volume";
    private const string ENV_PARAM = "Env_Volume"; // �s�W�G���ҭ��Ѽ� (�нT�O�P AudioManager �����]�w�@�P)

    // ���r�t�׽d��w�q
    private const float MIN_SPEED = 0.02f;
    private const float MAX_SPEED = 0.12f;
    private const int MAX_LEVEL = 10;

    private Coroutine demoTypingCoroutine;
    private string demoString = "這是劇情打字速度演示...";

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Initialize()
    {
        // �j�w���s�ƥ�
        ExitSetting.onClick.AddListener(OnClickExitSetting);
        if (ResetDefaultSetting != null)
        {
            ResetDefaultSetting.onClick.AddListener(OnClickResetDefaultSetting);
            ResetDefaultSetting.BindAudio();
        }
        IncreaseTextTypeSpeed.onClick.AddListener(OnClick_IncreaseTextTypeSpeed);
        DecreaseTextTypeSpeed.onClick.AddListener(OnClick_DecreaseTextTypeSpeed);

        // ���]�o�O�A�ۤv�g���X�R��k
        ExitSetting.BindAudio();
        IncreaseTextTypeSpeed.BindAudio();
        DecreaseTextTypeSpeed.BindAudio();

        // �j�w Slider �ƥ�
        BgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);
        SfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        EnvSlider.onValueChanged.AddListener(OnEnvSliderChanged); // �s�W�G�j�w���ҭ� Slider

        // �]�w Slider �̤j�̤p��
        BgmSlider.minValue = 0; BgmSlider.maxValue = 100;
        SfxSlider.minValue = 0; SfxSlider.maxValue = 100;
        EnvSlider.minValue = 0; EnvSlider.maxValue = 100; // �s�W�G�]�w���ҭ� Slider �d��

        // �j�w InputField �ƥ�
        if (PlayerNameInput != null) { PlayerNameInput.onEndEdit.AddListener(OnPlayerNameChanged); }

        // 綁定安全模式 Button
        if (SafeModeBtn != null)
        {
            SafeModeBtn.onClick.AddListener(OnClickSafeMode);
            SafeModeBtn.BindAudio();
        }

        //�M�Ϊ�l�]�w
        if (gameSetting != null)
        {
            ApplyBgmVolume(gameSetting.BgmMasterVolum);
            ApplySfxVolume(gameSetting.SfxMasterVolum);
            ApplyEnvVolume(gameSetting.EnvMasterVolum); // �s�W�G��l�����ҭ����q
            if (GameController.Instance != null)
                GameController.Instance.SetSaveMode(gameSetting.SafeMode);
        }
    }

    public void ShowSettingPanel()
    {
        RootPanel.SetActive(true);
        bool isGameScene = SceneController.Instance.CurrentStateEnum == SceneType.GameScene;
        if (!isGameScene)
        {
            PlayerNameInput.gameObject.SetActive(false);
        }
        if (SafeModeBtn != null)
            SafeModeBtn.gameObject.SetActive(isGameScene);
        if (SafeModeStatusText != null)
            SafeModeStatusText.gameObject.SetActive(isGameScene);

        UpdateUI();
        StartDemoTyping();
        StartCoroutine(ShowUI());
    }

    private void OnClickExitSetting()
    {
        // �������O�ɤ]�i�H�j��s�@���W�r
        if (PlayerNameInput != null)
        {
            OnPlayerNameChanged(PlayerNameInput.text);
        }
        StartCoroutine(HideUI());
    }

    private void OnClickResetDefaultSetting()
    {
        if (gameSetting == null || defaultGameSetting == null) return;

        // ���F���a�W�r�~�A��l�]�w��_���w�]�]�w�ɼƭȡC
        gameSetting.BgmMasterVolum = defaultGameSetting.BgmMasterVolum;
        gameSetting.SfxMasterVolum = defaultGameSetting.SfxMasterVolum;
        gameSetting.EnvMasterVolum = defaultGameSetting.EnvMasterVolum;
        gameSetting.TypeSpeed = defaultGameSetting.TypeSpeed;

        ApplyBgmVolume(gameSetting.BgmMasterVolum);
        ApplySfxVolume(gameSetting.SfxMasterVolum);
        ApplyEnvVolume(gameSetting.EnvMasterVolum);

        gameSetting.SafeMode = defaultGameSetting.SafeMode;
        if (GameController.Instance != null)
            GameController.Instance.SetSaveMode(gameSetting.SafeMode);

        UpdateUI();
        StartDemoTyping();
    }

    private void UpdateUI()
    {
        if (gameSetting == null) return;

        // 1. ��s���q UI
        BgmSlider.value = gameSetting.BgmMasterVolum;
        SfxSlider.value = gameSetting.SfxMasterVolum;
        EnvSlider.value = gameSetting.EnvMasterVolum; // �s�W�G��s���ҭ� Slider

        if (BgmValueText) BgmValueText.text = gameSetting.BgmMasterVolum.ToString();
        if (SfxValueText) SfxValueText.text = gameSetting.SfxMasterVolum.ToString();
        if (EnvValueText) EnvValueText.text = gameSetting.EnvMasterVolum.ToString(); // �s�W�G��s���ҭ��ƭȤ�r

        // 2. ��s���r�t�� UI
        int currentLevel = SpeedToLevel(gameSetting.TypeSpeed);
        TextTypeSpeed.text = currentLevel.ToString();

        // ��s���a�W�� UI
        if (PlayerNameInput != null && Player.Instance != null)
        {
            PlayerNameInput.text = Player.Instance.CharactorName;
        }

        // 同步安全模式文字
        UpdateSafeModeText();
    }

    // ================= ���a�W�ٱ���ϰ� =================
    private void OnPlayerNameChanged(string newName)
    {
        if (Player.Instance == null) { return; }
        if (string.IsNullOrEmpty(newName))
        {
            if (PlayerNameInput != null) PlayerNameInput.text = Player.Instance.CharactorName;
            return;
        }

        Player.Instance.CharactorName = newName;
    }

    // ================= 安全模式 =================
    private void OnClickSafeMode()
    {
        if (GameController.Instance == null) return;
        gameSetting.SafeMode = !GameController.Instance.isSafeMode;
        GameController.Instance.SetSaveMode(gameSetting.SafeMode);
        UpdateSafeModeText();
    }

    private void UpdateSafeModeText()
    {
        if (SafeModeStatusText == null || GameController.Instance == null) return;
        bool isOn = GameController.Instance.isSafeMode;
        SafeModeStatusText.text = isOn ? "已開啟" : "已關閉";
        Material mat = isOn ? SafeMode_OnMaterial : SafeMode_OffMaterial;
        if (mat != null) SafeModeStatusText.fontSharedMaterial = mat;
    }

    // ================= ���q����ϰ� =================
    private void OnBgmSliderChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        gameSetting.BgmMasterVolum = intValue;
        ApplyBgmVolume(intValue);
        if (BgmValueText) BgmValueText.text = intValue.ToString();
    }

    private void OnSfxSliderChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        gameSetting.SfxMasterVolum = intValue;
        ApplySfxVolume(intValue);
        if (SfxValueText) SfxValueText.text = intValue.ToString();
    }

    // �s�W�G���ҭ� Slider �ƭȧ��ܮɪ��B�z
    private void OnEnvSliderChanged(float value)
    {
        int intValue = Mathf.RoundToInt(value);
        gameSetting.EnvMasterVolum = intValue;
        ApplyEnvVolume(intValue);
        if (EnvValueText) EnvValueText.text = intValue.ToString();
    }

    private void ApplyBgmVolume(int volume0to100)
    {
        float db = ConvertToDecibel(volume0to100);
        if (AudioManager.Instance != null && AudioManager.Instance.MainMixer != null)
        {
            AudioManager.Instance.MainMixer.SetFloat(BGM_PARAM, db);
        }
    }

    private void ApplySfxVolume(int volume0to100)
    {
        float db = ConvertToDecibel(volume0to100);
        if (AudioManager.Instance != null && AudioManager.Instance.MainMixer != null)
        {
            AudioManager.Instance.MainMixer.SetFloat(SFX_PARAM, db);
        }
    }

    // �s�W�G�M�����ҭ��� AudioMixer
    private void ApplyEnvVolume(int volume0to100)
    {
        float db = ConvertToDecibel(volume0to100);
        if (AudioManager.Instance != null && AudioManager.Instance.MainMixer != null)
        {
            AudioManager.Instance.MainMixer.SetFloat(ENV_PARAM, db);
        }
    }

    private float ConvertToDecibel(int volume)
    {
        if (volume <= 0) return -80f;
        return 20f * Mathf.Log10(volume / 100f);
    }

    // ================= ���r�t�ױ���ϰ� =================
    private void OnClick_IncreaseTextTypeSpeed()
    {
        ModifySpeedLevel(1);
    }

    private void OnClick_DecreaseTextTypeSpeed()
    {
        ModifySpeedLevel(-1);
    }

    private void ModifySpeedLevel(int addLevel)
    {
        int currentLevel = SpeedToLevel(gameSetting.TypeSpeed);
        int newLevel = Mathf.Clamp(currentLevel + addLevel, 1, MAX_LEVEL);

        if (newLevel == currentLevel) return;

        float newSpeed = LevelToSpeed(newLevel);
        gameSetting.TypeSpeed = newSpeed;

        UpdateUI();
        StartDemoTyping();
    }

    private float LevelToSpeed(int level)
    {
        float t = (float)(level - 1) / (MAX_LEVEL - 1);
        return Mathf.Lerp(MAX_SPEED, MIN_SPEED, t);
    }

    private int SpeedToLevel(float speed)
    {
        float t = Mathf.InverseLerp(MAX_SPEED, MIN_SPEED, speed);
        return Mathf.RoundToInt(Mathf.Lerp(1, MAX_LEVEL, t));
    }

    // ================= �t�ܥ��r�ĪG =================
    private void StartDemoTyping()
    {
        if (DemoTypeSpeed == null) return;
        if (demoTypingCoroutine != null) StopCoroutine(demoTypingCoroutine);
        demoTypingCoroutine = StartCoroutine(DemoTypingProcess());
    }

    IEnumerator DemoTypingProcess()
    {
        DemoTypeSpeed.text = "";
        foreach (char c in demoString)
        {
            DemoTypeSpeed.text += c;
            yield return new WaitForSeconds(gameSetting.TypeSpeed);
        }
    }

    private IEnumerator ShowUI()
    {
        Animator.SetBool("isShow", true);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(15, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }

    private IEnumerator HideUI()
    {
        Animator.SetBool("isShow", false);
        yield return new WaitForEndOfFrame();
        CameraSetting.Instance.SetBlurTo(0, 0.2f);

        yield return new WaitForSeconds(0.3f);
    }
}
