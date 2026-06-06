using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地形分類：Road=車道、River=河道、Safe=安全地板（無Spawner）
/// 與 CRH_Spawner.LaneType 分開，避免混淆
/// </summary>
public enum TerrainLaneType { Road, River, Safe }

[System.Serializable]
public class TerrainConfig
{
    public string terrainName = "新地形";
    public GameObject prefab;
    [Tooltip("這個地形佔用幾個單位寬度（整數）")]
    public int width = 1;
    [Tooltip("生成機率籤數 (0~100或其他正整數均可)")]
    public int weight = 10;

    [Tooltip("打勾後，此地形將不會連續生成兩次（至少會間隔一個其他地形）")]
    public bool preventConsecutive = false;

    [Tooltip("Road=車道  River=河道  Safe=安全地板（地獄模式依此過濾）")]
    public TerrainLaneType laneType = TerrainLaneType.Road;
}

public class CRH_MapGenerator : MonoBehaviour
{
    [Header("關卡生成設定")]
    [Tooltip("開局起始生成的 Z 軸座標 (本地座標，往 Z- 遞減)")]
    public float startZ = 0f;
    public float goalWorldZPosition = 0f; // 【新增】記錄終點的實際 Z 座標

    [Tooltip("終點所在的格數 (N)")]
    public int goalRowIndex = 50;

    [Tooltip("終點之後多生成的緩衝格數")]
    public int extraRowsAfterGoal = 10;

    [Header("終點設定")]
    [Tooltip("終點地形的 Prefab")]
    public GameObject finishLinePrefab;
    [Tooltip("終點地形佔用的寬度")]
    public int finishLineWidth = 1;

    [Header("地形籤筒")]
    public List<TerrainConfig> terrains;

    // 內部變數
    private float currentZ;
    private Queue<GameObject> activeRows = new Queue<GameObject>();

    // 【新增】用來記錄上一次抽中並生成的地形
    private TerrainConfig lastSpawnedTerrain = null;

    /// <summary>
    /// 重置地圖：清理所有舊地形並一次性生成 N+extraRows 格關卡
    /// </summary>
    public void ResetMap(CRH_DifficultyConfig.DifficultyLevel level = null)
    {
        // 1. 回收所有 Spawner 的活躍物件（含預置在場景的 row）
        RecycleAllSpawnedObjects();

        // 2. 清空動態生成的地形
        while (activeRows.Count > 0)
        {
            GameObject oldRow = activeRows.Dequeue();
            if (oldRow != null)
                Destroy(oldRow);
        }
        activeRows.Clear();

        // 2. 重置起點 Z 座標與上次生成的紀錄
        currentZ = startZ;
        lastSpawnedTerrain = null;

        // 3. 一次生成 N + extraRows 格
        int totalRows = goalRowIndex + extraRowsAfterGoal;
        bool isHellMode = level != null && level.terrainFilter != TerrainFilter.None;
        int hellSafeCounter = 0;

        for (int i = 0; i < totalRows; i++)
        {
            if (i == goalRowIndex)
            {
                Vector3 localGoalPos = new Vector3(0, 0, currentZ);
                goalWorldZPosition = transform.TransformPoint(localGoalPos).z;

                SpawnRow(finishLinePrefab, finishLineWidth, level);
                lastSpawnedTerrain = null;
                hellSafeCounter = 0;
            }
            else
            {
                hellSafeCounter++;

                // 地獄模式：累積 10 格後，每格都有 50% 機會插入安全地形，直到成功為止
                bool spawnedSafe = false;
                if (isHellMode && hellSafeCounter >= 10)
                {
                    if (Random.value < 0.5f)
                        spawnedSafe = TrySpawnSafeRow(level);

                    if (spawnedSafe)
                        hellSafeCounter = 0;
                }

                if (!spawnedSafe)
                    SpawnRandomRow(level);
            }
        }

        Debug.Log($"地圖已重新生成！共生成 {totalRows} 格，終點位於第 {goalRowIndex} 格。");
    }

    /// <summary>
    /// 讓所有 row 收回自己生成的浮木/車輛（遊戲結束時呼叫）
    /// </summary>
    public void RecycleAllSpawnedObjects()
    {
        foreach (var spawner in FindObjectsOfType<CRH_Spawner>())
            spawner.RecycleAll();
    }

    private void SpawnRandomRow(CRH_DifficultyConfig.DifficultyLevel level)
    {
        if (terrains.Count == 0) return;

        TerrainFilter filter = level != null ? level.terrainFilter : TerrainFilter.None;

        List<TerrainConfig> validTerrains = new List<TerrainConfig>();
        int totalWeight = 0;

        foreach (var t in terrains)
        {
            if (filter == TerrainFilter.RiverOnly && t.laneType != TerrainLaneType.River)
                continue;
            if (filter == TerrainFilter.RoadOnly && t.laneType != TerrainLaneType.Road)
                continue;

            if (t.preventConsecutive && t == lastSpawnedTerrain)
                continue;

            if (t.weight > 0)
            {
                validTerrains.Add(t);
                totalWeight += t.weight;
            }
        }

        if (validTerrains.Count == 0 || totalWeight <= 0)
        {
            Debug.LogWarning("沒有符合條件的地形可以生成！（可能是受限於『不連續生成』規則，或權重總和為0）");
            return;
        }

        int randomValue = Random.Range(0, totalWeight);
        TerrainConfig selectedTerrain = null;
        int currentWeight = 0;

        foreach (var t in validTerrains)
        {
            currentWeight += t.weight;
            if (randomValue < currentWeight)
            {
                selectedTerrain = t;
                break;
            }
        }

        if (selectedTerrain != null && selectedTerrain.prefab != null)
        {
            SpawnRow(selectedTerrain.prefab, selectedTerrain.width, level);
            lastSpawnedTerrain = selectedTerrain;
        }
    }

    /// <summary>
    /// 從 terrains 清單中找出 Safe 地形並隨機生成一格，成功回傳 true
    /// </summary>
    private bool TrySpawnSafeRow(CRH_DifficultyConfig.DifficultyLevel level)
    {
        List<TerrainConfig> safeTerrains = new List<TerrainConfig>();
        int totalWeight = 0;

        foreach (var t in terrains)
        {
            if (t.laneType == TerrainLaneType.Safe && t.weight > 0 && t.prefab != null)
            {
                safeTerrains.Add(t);
                totalWeight += t.weight;
            }
        }

        if (safeTerrains.Count == 0 || totalWeight <= 0)
        {
            Debug.LogWarning("[地獄模式] 找不到任何 Safe 地形，跳過喘息地板生成。請在 Inspector 為地形設定 laneType = Safe。");
            return false;
        }

        int randomValue = Random.Range(0, totalWeight);
        TerrainConfig selected = null;
        int currentWeight = 0;

        foreach (var t in safeTerrains)
        {
            currentWeight += t.weight;
            if (randomValue < currentWeight)
            {
                selected = t;
                break;
            }
        }

        if (selected == null) return false;

        SpawnRow(selected.prefab, selected.width, level);
        lastSpawnedTerrain = null; // 不讓 Safe 影響下一格的 preventConsecutive 判斷
        return true;
    }

    private void SpawnRow(GameObject prefab, int width, CRH_DifficultyConfig.DifficultyLevel level)
    {
        if (prefab == null)
        {
            Debug.LogWarning("準備生成的地形 Prefab 為空！");
            return;
        }

        GameObject newRow = Instantiate(prefab, transform);
        newRow.transform.localPosition = new Vector3(0, 0, currentZ);
        newRow.transform.localRotation = Quaternion.identity;

        // 生成後立即套用難度給 row 內的所有 Spawner（在 Start() 執行前完成）
        if (level != null)
        {
            foreach (var spawner in newRow.GetComponentsInChildren<CRH_Spawner>())
                spawner.ApplyDifficulty(level);
        }

        activeRows.Enqueue(newRow);
        currentZ += width;
    }
}
