using System.Collections.Generic;
using UnityEngine;

public class CR_ObjectPoolManager : MonoBehaviour
{
    public static CR_ObjectPoolManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // 存放閒置物件的佇列
    private Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();

    // 【新增】紀錄每種物件「目前在場上的活躍數量」
    private Dictionary<string, int> activeCountDictionary = new Dictionary<string, int>();

    // 【新增】設定每種物件的數量上限 (預設 50 個)
    public int maxObjectCount = 50;

    // 從池子中拿取物件
    public GameObject SpawnFromPool(string poolKey, GameObject prefab, Vector3 position, Quaternion rotation)
    {
        // 如果字典裡還沒有這個 Key，就初始化它
        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary[poolKey] = new Queue<GameObject>();
            activeCountDictionary[poolKey] = 0;
        }

        // 【核心限制邏輯】檢查場上活躍數量是否已達上限
        if (activeCountDictionary[poolKey] >= maxObjectCount)
        {
            // 超過上限就不生成，回傳 null 通知 Spawner
            return null;
        }

        GameObject objectToSpawn;

        if (poolDictionary[poolKey].Count > 0)
        {
            // 池子有剩餘，拿出來重複使用
            objectToSpawn = poolDictionary[poolKey].Dequeue();
            objectToSpawn.SetActive(true);
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
        }
        else
        {
            // 池子空了就生一個新的
            objectToSpawn = Instantiate(prefab, position, rotation);
        }

        // 【新增】成功生成或拿出，活躍數量 +1
        activeCountDictionary[poolKey]++;

        return objectToSpawn;
    }

    // 將物件放回池子 (當車子碰到邊界 DespawnZone 時會呼叫)
    public void ReturnToPool(string poolKey, GameObject obj)
    {
        obj.SetActive(false);

        if (!poolDictionary.ContainsKey(poolKey))
        {
            poolDictionary[poolKey] = new Queue<GameObject>();
            activeCountDictionary[poolKey] = 0;
        }

        poolDictionary[poolKey].Enqueue(obj);

        // 【新增】成功回收，活躍數量 -1，空出名額讓下次可以生成
        if (activeCountDictionary[poolKey] > 0)
        {
            activeCountDictionary[poolKey]--;
        }
    }
}