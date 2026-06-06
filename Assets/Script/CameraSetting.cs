using LeTai.Asset.TranslucentImage;
using System.Collections;
using UnityEngine;

public class CameraSetting : MonoBehaviour
{
    public static CameraSetting Instance { get; private set; }

    public Camera mainCamera;
    public TranslucentImageSource TranslucentImageSource;

    // 用來記錄當前正在執行的模糊漸變協程
    private Coroutine blurCoroutine;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        // 【安全機制：極度重要】
        // 在遊戲開始時，複製一份設定檔給這台攝影機專用
        // 這樣動態修改 Strength 時，才不會把 Unity 專案資料夾裡的原始檔案給改壞了！
        if (TranslucentImageSource != null && TranslucentImageSource.BlurConfig != null)
        {
            TranslucentImageSource.BlurConfig = Instantiate(TranslucentImageSource.BlurConfig);
        }
    }

    /// <summary>
    /// 呼叫此方法來動態改變模糊強度
    /// </summary>
    /// <param name="targetStrength">目標模糊強度 (數值越大越糊)</param>
    /// <param name="duration">過渡時間 (秒)</param>
    public void SetBlurTo(float targetStrength, float duration)
    {
        // 防呆：確認有綁定 Source 和 Config
        if (TranslucentImageSource == null || TranslucentImageSource.BlurConfig == null)
        {
            Debug.LogWarning("TranslucentImageSource 或是它的 BlurConfig 沒有正確綁定！");
            return;
        }

        // 停止上一個漸變協程，避免互相拉扯
        if (blurCoroutine != null)
        {
            StopCoroutine(blurCoroutine);
        }

        // 如果時間小於等於 0，直接瞬間切換
        if (duration <= 0f)
        {
            TranslucentImageSource.BlurConfig.Strength = targetStrength;
            return;
        }

        // 啟動新的漸變協程
        blurCoroutine = StartCoroutine(Bluring(targetStrength, duration));
    }

    private IEnumerator Bluring(float targetStrength, float duration)
    {
        // 取得目前的模糊強度
        float startStrength = TranslucentImageSource.BlurConfig.Strength;
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            // 修改設定檔內的 Strength
            TranslucentImageSource.BlurConfig.Strength = Mathf.Lerp(startStrength, targetStrength, timeElapsed / duration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        // 確保數值精準到位
        TranslucentImageSource.BlurConfig.Strength = targetStrength;
        blurCoroutine = null;
    }
}