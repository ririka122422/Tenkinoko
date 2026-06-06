using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Home_HinaChangeWeather : MonoBehaviour
{
    [Header("霏那圖示設定")]
    public Image HinaStateImage;
    public Sprite HinaSleeping;
    public Sprite HinaPreparing;
    public Sprite HinaReady;

    [Header("其他UI設定")]
    public Button BtnChangeWeather;//點擊後開啟選擇天氣
    public TMP_Text HinaStateText;

    //吃過飯、體力足夠
    //建議情緒(現在霏那情緒不太穩定......)

    public void UpdateState()
    {
        HinaHomeState currentState = Hina.Instance.currentHomeState;
        int HinaSp = Hina.Instance.HinaSp;

        string hinaAbility = Hina.Instance.GetCurrentHinaAbilityDiscrip();
        string hinaMood = "";

        float HinaPositive = Hina.Instance.GetPositiveMultiplier();
        float HinaNegative = Hina.Instance.GetNegativeMultiplier();
        if (HinaPositive - HinaNegative >= 1)
        {
            hinaMood = "情緒穩定";
        }
        else if (HinaPositive - HinaNegative <= -1)
        {
            hinaMood = "情緒不穩";
        }
        else
        {
            hinaMood = "";
        }


        if (currentState == HinaHomeState.sleep)
        {
            BtnChangeWeather.interactable = false;
            HinaStateImage.sprite = HinaSleeping;
        }
        else 
        {
            if(HinaSp >= 8)
            {
                BtnChangeWeather.interactable = true;
                HinaStateImage.sprite = HinaReady;
            }
            else
            {
                BtnChangeWeather.interactable = false;
                HinaStateImage.sprite = HinaPreparing;
            }
        }

        HinaStateText.text =
            $"{hinaMood}\n" +
            $"能力：{hinaAbility}\n";
    }
}
