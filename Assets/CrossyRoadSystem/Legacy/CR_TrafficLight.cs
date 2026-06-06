using System.Collections;
using UnityEngine;

public class CR_TrafficLight : MonoBehaviour
{
    [Header("紅綠燈群組 (帶有 Collider 的透明物件)")]
    public GameObject[] routeA_StopLines;
    public GameObject[] routeB_StopLines;

    [Header("時間設定")]
    public float greenLightDuration = 5f; // 綠燈持續時間
    public float allRedBufferTime = 5f;   // 雙向皆紅燈的等待淨空時間

    void Start()
    {
        // 遊戲開始時，啟動紅綠燈循環協程
        StartCoroutine(TrafficLightCycle());
    }

    private IEnumerator TrafficLightCycle()
    {
        while (true) // 無限循環
        {
            // 階段 1：A 綠燈，B 紅燈
            SetLights(false, true);
            yield return new WaitForSeconds(greenLightDuration);

            // 階段 2：切換緩衝 (雙向皆紅燈，讓路口車輛清空)
            SetLights(true, true);
            yield return new WaitForSeconds(allRedBufferTime);

            // 階段 3：A 紅燈，B 綠燈
            SetLights(true, false);
            yield return new WaitForSeconds(greenLightDuration);

            // 階段 4：切換緩衝 (雙向皆紅燈)
            SetLights(true, true);
            yield return new WaitForSeconds(allRedBufferTime);
        }
    }

    // 控制隱形牆開關的輔助函式 (true 代表紅燈/開啟阻擋，false 代表綠燈/關閉阻擋)
    private void SetLights(bool routeA_Red, bool routeB_Red)
    {
        foreach (var line in routeA_StopLines)
        {
            line.SetActive(routeA_Red);
        }

        foreach (var line in routeB_StopLines)
        {
            line.SetActive(routeB_Red);
        }
    }
}