using UnityEngine;
using UnityEngine.UI;

public class Phone_AchievementUI : MonoBehaviour
{
    public static Phone_AchievementUI Instance;
    public GameObject AchievementPanel;

    [SerializeField] Button ButtonClosePanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ButtonClosePanel.onClick.AddListener(OnclickClosePanel);
    }

    public  void Show()
    {
        AchievementPanel.SetActive(true);
    }

    public void OnclickClosePanel()
    {
        Close();
    }
    public void Close()
    {
        AchievementPanel.SetActive(false);
    }
}
