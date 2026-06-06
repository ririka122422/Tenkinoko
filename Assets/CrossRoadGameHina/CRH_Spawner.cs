using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 通用生成器
/// 生成的物件會作為此 Spawner 的子物件，方便在 Hierarchy 管理
/// 支援 Road（車輛）和 River（浮木）兩種通道類型
/// </summary>
public class CRH_Spawner : MonoBehaviour
{
    public enum LaneType { Road, River }

    [Header("通道類型")]
    public LaneType laneType = LaneType.Road;

    [Header("生成設定")]
    public GameObject prefabToSpawn;
    public int maxActiveObjects = 5;

    [Header("時間間隔 (秒)")]
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 4.0f;

    [Header("速度")]
    public float minSpeed = 3f;
    public float maxSpeed = 6f;

    // --- 內部 ---
    private Queue<GameObject> localPool = new Queue<GameObject>();
    private List<GameObject> activeObjects = new List<GameObject>();
    private int currentActiveCount = 0;
    private float nextSpawnTime;

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnObject();
            SetNextSpawnTime();
        }
    }

    private void SpawnObject()
    {
        if (prefabToSpawn == null) return;
        if (currentActiveCount >= maxActiveObjects) return;

        GameObject obj;

        if (localPool.Count > 0)
        {
            obj = localPool.Dequeue();
            obj.transform.position = transform.position;
            obj.transform.rotation = transform.rotation;
            obj.transform.SetParent(null); // 啟用後脫離父子關係，避免 Spawner 被刪除時連帶消失
            obj.SetActive(true);
        }
        else
        {
            obj = Instantiate(prefabToSpawn, transform.position, transform.rotation);
        }

        currentActiveCount++;
        activeObjects.Add(obj);

        float speed = Random.Range(minSpeed, maxSpeed);

        if (laneType == LaneType.Road)
        {
            var roadObj = obj.GetComponent<CRH_RoadObject>();
            if (roadObj != null) roadObj.Initialize(this, speed);
            else Debug.LogWarning($"[Spawner] {prefabToSpawn.name} 缺少 CRH_RoadObject！");
        }
        else
        {
            var logObj = obj.GetComponent<CRH_FloatingLog>();
            if (logObj != null) logObj.Initialize(this, speed);
            else Debug.LogWarning($"[Spawner] {prefabToSpawn.name} 缺少 CRH_FloatingLog！");
        }
    }

    public void ApplyDifficulty(CRH_DifficultyConfig.DifficultyLevel level)
    {
        if (laneType == LaneType.Road)
        {
            minSpeed = level.carMinSpeed;
            maxSpeed = level.carMaxSpeed;
            minSpawnInterval = level.carMinInterval;
            maxSpawnInterval = level.carMaxInterval;
            maxActiveObjects = level.carMaxActive;
        }
        else
        {
            minSpeed = level.logMinSpeed;
            maxSpeed = level.logMaxSpeed;
            minSpawnInterval = level.logMinInterval;
            maxSpawnInterval = level.logMaxInterval;
            maxActiveObjects = level.logMaxActive;
        }
    }

    public void ReturnObjectToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(transform);
        localPool.Enqueue(obj);
        activeObjects.Remove(obj);
        if (currentActiveCount > 0) currentActiveCount--;
    }

    /// <summary>
    /// 將此 Spawner 所有活躍中的物件全部回收到 Pool
    /// </summary>
    public void RecycleAll()
    {
        var toRecycle = new List<GameObject>(activeObjects);
        foreach (var obj in toRecycle)
        {
            if (obj != null)
                ReturnObjectToPool(obj);
        }
        activeObjects.Clear();
    }

    private void SetNextSpawnTime()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = laneType == LaneType.Road ? Color.red : Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.3f);
        Gizmos.DrawRay(transform.position, transform.forward * 2f);
    }
}
