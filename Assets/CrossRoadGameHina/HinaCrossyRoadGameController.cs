using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CRH_GameResult
{
    None,       // 尚未結束
    Arrive,     // 抵達終點 (勝利)
    HitByCar,   // 被車撞飛 (失敗)
    FallDeath,  // 掉落深淵/水裡 (失敗)
    GiveUp      // 玩家主動放棄 (失敗)
}

// ==========================================
// 控制器 - 改為 Enum 管理
// ==========================================
public class HinaCrossyRoadGameController : MonoBehaviour
{
    public static HinaCrossyRoadGameController Instance;

    [Header("UI 設定")]
    public GameObject CanvasRoot;
    public Button StopGame;
    [SerializeField] TMP_Text TMP_DifficultyLabel;

    [Header("場景設定")]
    public GameObject GameRoot;
    public Transform SpawnPoint;

    [Header("系統綁定")]
    public CRH_MapGenerator mapGenerator;

    [Header("難度設定")]
    [Tooltip("難度數值設定檔（ScriptableObject）")]
    public CRH_DifficultyConfig difficultyConfig;
    [Tooltip("0=Easy / 1=Normal / 2=Hard，對應 DifficultyConfig 的 levels 陣列")]
    public int difficultyIndex = 0;

    // 外部事件用
    public bool IsGameFinished = false;

    // 替換原本的 IsWin 為 Enum
    public CRH_GameResult FinalResult = CRH_GameResult.None;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        GameRoot.SetActive(false);
        CanvasRoot.SetActive(false);

        if (StopGame != null)
            StopGame.onClick.AddListener(ForceStopGame);
    }

    public void StartGame()
    {
        GameRoot.SetActive(true);
        CanvasRoot.SetActive(true);

        IsGameFinished = false;
        FinalResult = CRH_GameResult.None;

        if (difficultyConfig == null)
        {
            Debug.LogWarning("未綁定 DifficultyConfig！無法套用難度設定。");
            return;
        }

        int clampedIndex = Mathf.Clamp(difficultyIndex, 0, difficultyConfig.levels.Length - 1);
        var level = difficultyConfig.levels[clampedIndex];

        if (TMP_DifficultyLabel != null)
            TMP_DifficultyLabel.text = $"{clampedIndex + 1}/{difficultyConfig.levels.Length}";

        if (mapGenerator != null)
        {
            mapGenerator.goalRowIndex = level.goalDistance;
            mapGenerator.ResetMap(level);
        }
        else
        {
            Debug.LogWarning("未綁定 MapGenerator！無法重置地圖。");
        }

        if (SpawnPoint != null)
            CRH_HinaController.Instance.SetPosistion(SpawnPoint);

        CRH_HinaController.Instance.Active();
    }

    public void StartGameWithDifficulty(int index)
    {
        difficultyIndex = index;
        StartGame();
    }

    public void GameWin()
    {
        CRH_HinaController.Instance.ShowFeedback("成功抵達！", 2f);
        StartCoroutine(EndGameRoutine(2f, CRH_GameResult.Arrive));
    }

    // 將失敗拆分，接收傳入的原因
    public void GameOver(CRH_GameResult failReason)
    {
        if (failReason == CRH_GameResult.HitByCar)
            CRH_HinaController.Instance.ShowFeedback("被撞到了...", 2f);
        else if (failReason == CRH_GameResult.FallDeath)
            CRH_HinaController.Instance.ShowFeedback("掉下去了...", 2f);

        StartCoroutine(EndGameRoutine(2f, failReason));
    }

    public void ForceStopGame()
    {
        StopAllCoroutines();
        CRH_HinaController.Instance.EndGame();
        mapGenerator?.RecycleAllSpawnedObjects();
        GameRoot.SetActive(false);
        CanvasRoot.SetActive(false);

        FinalResult = CRH_GameResult.GiveUp;
        IsGameFinished = true;
        Debug.Log("霏那過馬路：玩家已強制中斷修練。");
    }

    private IEnumerator EndGameRoutine(float delay, CRH_GameResult result)
    {
        CRH_HinaController.Instance.EndGame();
        yield return new WaitForSeconds(delay);

        mapGenerator?.RecycleAllSpawnedObjects();
        GameRoot.SetActive(false);
        CanvasRoot.SetActive(false);

        FinalResult = result;
        IsGameFinished = true;
    }
}
