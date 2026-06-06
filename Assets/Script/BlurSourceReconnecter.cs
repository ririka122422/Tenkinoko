using UnityEngine;
using UnityEngine.SceneManagement;
// ⚠️ 注意：必須引入 Translucent Image 的命名空間
using LeTai.Asset.TranslucentImage;

[RequireComponent(typeof(TranslucentImage))]
public class BlurSourceReconnecter : MonoBehaviour
{
    private TranslucentImage translucentImage;

    private void Awake()
    {
        // 抓取掛在同一個物件上的 TranslucentImage 元件
        translucentImage = GetComponent<TranslucentImage>();
        if (translucentImage == null) return;

        // 在新場景中尋找帶有 TranslucentImageSource 的攝影機
        Camera maincam = Camera.main;
        TranslucentImageSource newSource = maincam.gameObject.GetComponent<TranslucentImageSource>();

        if (newSource != null)
        {
            // 重新綁定！
            translucentImage.source = newSource;
        }
        // 訂閱「場景載入完成」的事件
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // 物件銷毀時，取消訂閱以避免記憶體洩漏
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 當任何新場景載入完成時，這段程式碼會自動執行
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindSource(scene);
    }

    private void FindSource(Scene scene)
    {
        if (translucentImage == null) return;

        // 在新場景中尋找帶有 TranslucentImageSource 的攝影機
        Camera maincam = Camera.main;
        //Debug.Log("CamFind");
        TranslucentImageSource newSource = maincam.gameObject.GetComponent<TranslucentImageSource>();

        if (newSource != null)
        {
            // 重新綁定！
            translucentImage.source = newSource;
        }
        else
        {
            Debug.LogWarning($"在場景 {scene.name} 中找不到 TranslucentImageSource，模糊效果將失效！請確認該場景的 Main Camera 有掛載 Source 腳本。");
        }
    }
}