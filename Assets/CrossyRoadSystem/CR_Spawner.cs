using UnityEngine;

public class CR_Spawner : MonoBehaviour
{
    [Header("生成設定")]
    public GameObject prefabToSpawn; // 要生成的預置物
    public string poolKey;           // 對應物件池的 Key (例如 "Car_Red")

    [Header("時間設定 (隨機區間)")]
    public float minSpawnInterval = 2f; // 最快幾秒生出一台
    public float maxSpawnInterval = 5f; // 最慢幾秒生出一台

    private float nextSpawnTime;

    void Start()
    {
        SetNextSpawnTime(); // 遊戲開始時先決定第一次生成的時間
    }

    void Update()
    {
        // 當時間到達我們預定的下一個時間點時
        if (Time.time >= nextSpawnTime)
        {
            SpawnObject();
            SetNextSpawnTime(); // 生成完後，重新抽一次下一次的間隔時間
        }
    }

    private void SpawnObject()
    {
        if (prefabToSpawn == null) return;

        // 嘗試從物件池生成。如果該物件在場上已經滿 50 個，會得到 null
        GameObject obj = CR_ObjectPoolManager.Instance.SpawnFromPool(poolKey, prefabToSpawn, transform.position, transform.rotation);

        // 如果 obj 不是 null (代表沒有超過數量上限，成功拿到了)
        if (obj != null)
        {
            CR_RoadObject roadObj = obj.GetComponent<CR_RoadObject>();
            if (roadObj != null)
            {
                roadObj.poolKey = poolKey;
                roadObj.Initilize(); // 呼叫你的初始化函數，重置面向與紅綠燈狀態
            }
        }
    }

    private void SetNextSpawnTime()
    {
        // 【核心隨機邏輯】在最大值與最小值之間取亂數，達成隨機時間區間生成
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    // 編輯器輔助：讓你在場景編輯畫面可以直接看到生成點和面朝方向
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.position, 0.3f);
        Gizmos.DrawRay(transform.position, transform.forward * 2f);
    }
}