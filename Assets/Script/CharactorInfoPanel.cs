using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharactorInfoPanel : MonoBehaviour
{
    [Header("共用 UI")]
    public Image HinaLive2D;
    public Image KaoruLive2D;

    [SerializeField] GameObject RootPanel;

    [SerializeField] Button Button_CloseInfoPanel;
    [SerializeField] Button Button_ShowHinaPanel;
    [SerializeField] Button Button_ShowKaoruPanel;

    [Header("Hina 專屬 UI")]
    [SerializeField] GameObject group_HinaStats; // 用一個空的GameObject把Hina專屬的UI包起來，方便一次開關
    [SerializeField] TMP_Text text_HinaFavorability; // 好感度
    [SerializeField] TMP_Text text_HinaMood;
    [SerializeField] TMP_Text text_HinaStability;

    [Header("Kaoru 專屬 UI")]
    [SerializeField] GameObject group_KaoruStats; // 如果 Kaoru 以後有專屬數值，放在這裡
    [SerializeField] TMP_Text text_KaoruFavorability; // 好感度

    private void Start()
    {
        Button_CloseInfoPanel.onClick.AddListener(ClosePanel);
        if(Button_ShowHinaPanel != null) Button_ShowHinaPanel.onClick.AddListener(() => ShowCharactorInfo(CharactorName.Hina));
        if (Button_ShowHinaPanel != null )Button_ShowKaoruPanel.onClick.AddListener(() => ShowCharactorInfo(CharactorName.Kaoru));
        ClosePanel();
    }

    public void UpdateUi() 
    {
        //hina
        text_HinaFavorability.text = $"{Hina.Instance.Favorability}";
        text_HinaMood.text = $"{Hina.Instance.CurrentMood}";
        text_HinaStability.text = $"{Hina.Instance.MoodStability}";

        //kaoru
        text_KaoruFavorability.text = $"好感值：{Kaoru.Instance.Favorability}";
    }

    public void ShowCharactorInfo(CharactorName charactorName)
    {
        SetUpPanel();
        UpdateUi();
        switch (charactorName)
        {
            case CharactorName.Hina:
                ShowHinaInfo();
                break;
            case CharactorName.Kaoru:
                ShowKaoruInfo();
                break;
            default:
                break;
        }
    }

    private void SetUpPanel()
    {
        RootPanel.SetActive(true);
        Button_CloseInfoPanel.gameObject.SetActive(true);
        group_KaoruStats.SetActive(false);
        group_HinaStats.SetActive(false);
    }
    private void ShowHinaInfo()
    {
        group_HinaStats.SetActive(true);
        HinaLive2D.sprite = ImageManager.Instance.GetCgByName("Hina_Normal"); 
    }

    private void ShowKaoruInfo()
    {
        group_KaoruStats.SetActive(true);
        KaoruLive2D.sprite = ImageManager.Instance.GetCgByName("Kaoru_Normal");
    }

    public void ClosePanel()
    {
        RootPanel.SetActive(false);
        group_KaoruStats.SetActive(false);
        group_HinaStats.SetActive(false);
        Button_CloseInfoPanel.gameObject.SetActive(false);
    }
}

