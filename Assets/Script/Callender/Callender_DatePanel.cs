using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Callender_DatePanel : MonoBehaviour
{
    [SerializeField] TMP_Text DateText;
    [SerializeField] TMP_Text Note;

    [SerializeField] Image selfPanel;     // 背景圖
    [SerializeField] Image WeatherImage;  // 天氣圖

    /// <summary>
    /// 設定面板資訊
    /// </summary>
    /// <param name="day">日期</param>
    /// <param name="finalWeatherIcon">天氣圖</param>
    /// <param name="finalWeatherAlpha">天氣透明度</param>
    /// <param name="bgSprite">背景圖</param>
    /// <param name="isVisible">是否顯示內容 (false則隱藏但保留佔位)</param>
    public void SetUpPanel(string day, Sprite finalWeatherIcon, float finalWeatherAlpha, Sprite bgSprite, bool isVisible)
    {
        // 如果不顯示，直接關閉所有視覺元件，但保持 GameObject 啟動以維持 Grid 排版
        if (!isVisible)
        {
            selfPanel.enabled = false;
            DateText.enabled = false;
            WeatherImage.enabled = false;
            if (Note != null) Note.enabled = false;
            return;
        }

        // --- 若顯示，則開啟元件並設定數值 ---

        // 1. 背景
        selfPanel.enabled = true;
        if (bgSprite != null)
        {
            selfPanel.sprite = bgSprite;
            selfPanel.color = Color.white; // 確保不透明且原色顯示
        }

        // 2. 日期文字
        DateText.enabled = true;
        DateText.text = day;

        // 3. 天氣圖示
        if (finalWeatherIcon != null)
        {
            WeatherImage.enabled = true;
            WeatherImage.sprite = finalWeatherIcon;

            Color c = WeatherImage.color;
            c.a = finalWeatherAlpha;
            WeatherImage.color = c;
        }
        else
        {
            WeatherImage.enabled = false;
        }

        // 4. Note (如果有)
        if (Note != null)
        {
            Note.enabled = true;
            Note.text = "";
        }
    }
}