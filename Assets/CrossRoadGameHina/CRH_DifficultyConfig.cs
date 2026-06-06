using UnityEngine;

/// <summary>
/// 難度管理器
/// 可由外部 (GameController) 設定難度等級，也可自動隨時間提升
/// </summary>
public enum TerrainFilter { None, RiverOnly, RoadOnly }

[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "CRH/DifficultyConfig")]
public class CRH_DifficultyConfig : ScriptableObject
{
    [System.Serializable]
    public class DifficultyLevel
    {
        public string levelName = "Easy";

        [Header("關卡設定")]
        [Tooltip("距離終點的格數")]
        public int goalDistance = 30;

        [Header("地形過濾")]
        [Tooltip("None=混合 / RiverOnly=全河道 / RoadOnly=全車道")]
        public TerrainFilter terrainFilter = TerrainFilter.None;

        [Header("車道設定")]
        public float carMinSpeed = 2f;
        public float carMaxSpeed = 4f;
        public float carMinInterval = 2.5f;
        public float carMaxInterval = 4.5f;
        public int carMaxActive = 3;

        [Header("河道設定")]
        public float logMinSpeed = 1.5f;
        public float logMaxSpeed = 3f;
        public float logMinInterval = 1.5f;
        public float logMaxInterval = 3.5f;
        public int logMaxActive = 4;

        [Header("河道死亡判定 (掉水裡的寬容時間)")]
        [Tooltip("玩家踩空後幾秒才算落水死亡，設 0 = 立即死亡")]
        public float waterDeathDelay = 0.3f;
    }

    public DifficultyLevel[] levels = new DifficultyLevel[]
    {
        new DifficultyLevel
        {
            levelName = "Easy",
            goalDistance = 30,
            terrainFilter = TerrainFilter.None,
            carMinSpeed = 2f, carMaxSpeed = 3.5f,
            carMinInterval = 2.5f, carMaxInterval = 4.5f, carMaxActive = 3,
            logMinSpeed = 1.5f, logMaxSpeed = 2.5f,
            logMinInterval = 1.5f, logMaxInterval = 3f, logMaxActive = 5,
            waterDeathDelay = 0.5f
        },
        new DifficultyLevel
        {
            levelName = "Normal",
            goalDistance = 50,
            terrainFilter = TerrainFilter.None,
            carMinSpeed = 3f, carMaxSpeed = 5f,
            carMinInterval = 1.8f, carMaxInterval = 3.5f, carMaxActive = 4,
            logMinSpeed = 2f, logMaxSpeed = 3.5f,
            logMinInterval = 1.2f, logMaxInterval = 2.5f, logMaxActive = 4,
            waterDeathDelay = 0.3f
        },
        new DifficultyLevel
        {
            levelName = "Hard",
            goalDistance = 80,
            terrainFilter = TerrainFilter.None,
            carMinSpeed = 4.5f, carMaxSpeed = 7f,
            carMinInterval = 1.2f, carMaxInterval = 2.5f, carMaxActive = 5,
            logMinSpeed = 3f, logMaxSpeed = 5f,
            logMinInterval = 0.8f, logMaxInterval = 1.8f, logMaxActive = 3,
            waterDeathDelay = 0.1f
        },
        new DifficultyLevel
        {
            levelName = "Expert",
            goalDistance = 100,
            terrainFilter = TerrainFilter.None,
            carMinSpeed = 6f, carMaxSpeed = 9f,
            carMinInterval = 0.8f, carMaxInterval = 1.5f, carMaxActive = 6,
            logMinSpeed = 4f, logMaxSpeed = 6.5f,
            logMinInterval = 0.6f, logMaxInterval = 1.2f, logMaxActive = 3,
            waterDeathDelay = 0.05f
        },
        new DifficultyLevel
        {
            levelName = "Hell",
            goalDistance = 120,
            terrainFilter = TerrainFilter.RiverOnly,
            carMinSpeed = 0f, carMaxSpeed = 0f,
            carMinInterval = 999f, carMaxInterval = 999f, carMaxActive = 0,
            logMinSpeed = 6f, logMaxSpeed = 10f,
            logMinInterval = 0.4f, logMaxInterval = 0.9f, logMaxActive = 2,
            waterDeathDelay = 0f
        },
        new DifficultyLevel
        {
            levelName = "Hell2",
            goalDistance = 150,
            terrainFilter = TerrainFilter.RoadOnly,
            carMinSpeed = 8f, carMaxSpeed = 14f,
            carMinInterval = 0.5f, carMaxInterval = 1.2f, carMaxActive = 8,
            logMinSpeed = 0f, logMaxSpeed = 0f,
            logMinInterval = 999f, logMaxInterval = 999f, logMaxActive = 0,
            waterDeathDelay = 0f
        }
    };
}
