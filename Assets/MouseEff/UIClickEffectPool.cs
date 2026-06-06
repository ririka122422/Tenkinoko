using UnityEngine;
using UnityEngine.Pool; // 引用物件池命名空間

public class UIClickEffectPool : MonoBehaviour
{
    [Header("設定")]
    public GameObject effectPrefab; // 拖入剛剛做的 UI Prefab
    public RectTransform vfxCanvas; // 拖入 VFX_Canvas

    private ObjectPool<GameObject> _pool;

    void Start()
    {
        // 初始化物件池
        _pool = new ObjectPool<GameObject>(
            createFunc: () =>
            {
                // 1. 生成時，強制設定父物件為 VFX_Canvas
                GameObject obj = Instantiate(effectPrefab, vfxCanvas);
                // 2. 修正縮放比例 (防止變形)
                obj.transform.localScale = Vector3.one;
                return obj;
            },
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            defaultCapacity: 10,
            maxSize: 20
        );
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SpawnEffect();
        }
    }

    void SpawnEffect()
    {
        GameObject effect = _pool.Get();

        // --- 關鍵：將滑鼠的螢幕座標 轉換為 UI Canvas 的座標 ---
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            vfxCanvas,              // 參照的矩形 (我們的 Canvas)
            Input.mousePosition,    // 滑鼠位置
            null,                   // Overlay 模式下 Camera 填 null 即可
            out localPoint          // 輸出座標
        );

        // 設定位置
        effect.GetComponent<RectTransform>().anchoredPosition = localPoint;

        // 啟動回收倒數 (假設動畫長度 0.5 秒)
        StartCoroutine(ReturnToPool(effect, 0.5f));
    }

    // 延遲回收
    System.Collections.IEnumerator ReturnToPool(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        _pool.Release(obj);
    }
}