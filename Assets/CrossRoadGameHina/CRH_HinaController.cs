// ==========================================
// 定義遊戲結果的 Enum
// ==========================================
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 霏那 (Hina) 過馬路控制器 - 整數對齊與防沉入融合版
/// </summary>
public class CRH_HinaController : MonoBehaviour
{
    public static CRH_HinaController Instance;

    [Header("遊戲設定")]
    public GameObject PlayerCollider;
    public bool isGameFinish = true;

    [Header("狀態與回饋 UI")]
    public TMP_Text feedbackText;
    public TMP_Text distanceText; // 【新增】顯示距離的 UI 文字
    public Vector3 textFixedRotation = new Vector3(90, 0, 0);

    public bool isStunned = false;

    [Header("移動設定")]
    public float gridSize = 1f;
    public float moveDuration = 0.15f;
    public float jumpPower = 0.5f;
    public Ease moveEase = Ease.Linear;
    public LayerMask obstacleLayer;

    [Header("腳底偵測與高度校正")]
    public float modelYOffset = 0.5f;
    public float groundCheckDist = 1.0f;
    public LayerMask groundLayer;
    public LayerMask logLayer;

    [Header("自由落下")]
    public float gravity = 22f;
    public float maxFallSpeed = 20f;
    public float deathYThreshold = -3f;

    // --- 狀態 ---
    private bool isMoving = false;
    private Vector3 queuedDirection = Vector3.zero;

    public bool isOnLog = false;
    private CRH_FloatingLog currentLog = null;

    private bool isFalling = false;
    private float velocityY = 0f;
    private bool deathTriggered = false;

    private Tween moveTween = null;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Active()
    {
        isGameFinish = false;
        isStunned = false;
        deathTriggered = false;
        isMoving = false;
        isFalling = false;
        isOnLog = false;
        currentLog = null;
        velocityY = 0f;
        queuedDirection = Vector3.zero;

        KillMoveTween();
        PlayerCollider.SetActive(true);
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    public void EndGame()
    {
        isGameFinish = true;
        KillMoveTween();
        PlayerCollider.SetActive(false);
    }

    public void ShowFeedback(string message, float duration)
    {
        if (feedbackText == null) return;
        feedbackText.text = message;
        feedbackText.gameObject.SetActive(true);
        feedbackText.DOKill();
        feedbackText.color = new Color(feedbackText.color.r, feedbackText.color.g, feedbackText.color.b, 1f);
        feedbackText.DOFade(0f, 0.2f).SetDelay(duration).OnComplete(() => feedbackText.gameObject.SetActive(false));
    }

    public void SetPosistion(Vector3 pos)
    {
        KillMoveTween();
        transform.position = new Vector3(Mathf.Round(pos.x), pos.y, Mathf.Round(pos.z));
        velocityY = 0f;
        isFalling = false;
        isMoving = false;
        isOnLog = false;
    }
    public void SetPosistion(Transform t) => SetPosistion(t.position);

    // ==========================================
    // 碰撞事件橋接
    // ==========================================
    public void OnChildTriggerEnter(Collider other)
    {
        if (isGameFinish) return;

        if (other.CompareTag("CRH_Finish"))
            HinaCrossyRoadGameController.Instance.GameWin();
        else if (other.CompareTag("Tag_Car"))
            TriggerHitDeath(); // 改為明確的被車撞死
    }
    public void OnChildTriggerExit(Collider other) { }

    // ==========================================
    // Update 邏輯
    // ==========================================
    void Update()
    {
        if (isGameFinish || isStunned) return;

        GetPlayerMove();

        if (isFalling)
        {
            ApplyFall();
        }
        else if (!isMoving && !isOnLog)
        {
            CheckSupportUnderFeet();
        }

        CheckFallDeath();
        UpdateDistanceUI(); // 【新增】更新距離 UI
    }
    private void UpdateDistanceUI()
    {
        if (distanceText != null && HinaCrossyRoadGameController.Instance.mapGenerator != null)
        {
            // 取得 MapGenerator 紀錄的終點 Z 軸座標
            float goalZ = HinaCrossyRoadGameController.Instance.mapGenerator.goalWorldZPosition;

            // 計算與玩家的距離，確保不出現負數，並取整數
            int distance = Mathf.Max(0, Mathf.RoundToInt(goalZ - transform.position.z));

            if (distance <= 0)
            {
                distanceText.text = $"抵達終點。";
            }
            else
            {
                distanceText.text = $"距離終點: {distance}格";
            }
        }
    }

    void LateUpdate()
    {
        if (feedbackText != null && feedbackText.gameObject.activeSelf)
            feedbackText.transform.rotation = Quaternion.Euler(textFixedRotation);
    }

    private void GetPlayerMove()
    {
        Vector3 inputDir = Vector3.zero;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) inputDir = Vector3.forward;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) inputDir = Vector3.back;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) inputDir = Vector3.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) inputDir = Vector3.right;

        if (inputDir != Vector3.zero)
        {
            if (!isMoving) AttemptMove(inputDir);
            else queuedDirection = inputDir;
        }
    }

    public void ReceiveMouseInput(Vector3 inputDir)
    {
        if (isGameFinish || isStunned || inputDir == Vector3.zero) return;
        if (!isMoving) AttemptMove(inputDir);
        else queuedDirection = inputDir;
    }

    private void AttemptMove(Vector3 direction)
    {
        if (isFalling) return;

        bool canJump = isOnLog || CheckFeetSupport(out _, out _, out _);
        if (!canJump) return;

        float currentX = Mathf.Round(transform.position.x);
        float currentZ = Mathf.Round(transform.position.z);

        Vector3 targetPos = transform.position + (direction * gridSize);
        bool hitObstacle = Physics.Raycast(transform.position + (Vector3.up * 0.1f), direction, gridSize, obstacleLayer);

        if (!hitObstacle)
        {
            isMoving = true;
            isFalling = false;
            isOnLog = false;
            currentLog = null;
            queuedDirection = Vector3.zero;

            transform.DOLookAt(new Vector3(targetPos.x, transform.position.y, targetPos.z), moveDuration * 0.5f);

            moveTween = transform.DOJump(targetPos, jumpPower, 1, moveDuration)
                .SetEase(moveEase)
                .OnComplete(() => OnLanded(targetPos));
        }
        else
        {
            queuedDirection = Vector3.zero;
        }
    }

    private void OnLanded(Vector3 preciseTarget)
    {
        isMoving = false;
        velocityY = 0f;

        transform.position = new Vector3(Mathf.Round(preciseTarget.x), transform.position.y, Mathf.Round(preciseTarget.z));

        if (CheckFeetSupport(out bool onLog, out CRH_FloatingLog hitLog, out float surfaceY))
        {
            isFalling = false;

            if (onLog && hitLog != null)
            {
                isOnLog = true;
                currentLog = hitLog;
                hitLog.NotifyPlayerLanded(this, surfaceY);
            }
            else
            {
                transform.position = new Vector3(transform.position.x, surfaceY, transform.position.z);
            }
        }
        else
        {
            isFalling = true;
            isOnLog = false;
            velocityY = 0f;
        }

        if (queuedDirection != Vector3.zero && !isGameFinish && !isStunned)
        {
            Vector3 dir = queuedDirection;
            queuedDirection = Vector3.zero;
            AttemptMove(dir);
        }
    }

    private bool CheckFeetSupport(out bool outOnLog, out CRH_FloatingLog hitLog, out float surfaceY)
    {
        outOnLog = false;
        hitLog = null;
        surfaceY = transform.position.y;

        Vector3 origin = transform.position + Vector3.up * 0.1f;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit groundHit, groundCheckDist, groundLayer))
        {
            surfaceY = groundHit.point.y + modelYOffset;
            return true;
        }

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit logHit, groundCheckDist, logLayer))
        {
            var log = logHit.collider.GetComponent<CRH_FloatingLog>();
            if (log != null)
            {
                outOnLog = true;
                hitLog = log;
                surfaceY = logHit.point.y + modelYOffset;
                return true;
            }
        }

        return false;
    }

    private void CheckSupportUnderFeet()
    {
        if (!CheckFeetSupport(out _, out _, out _))
        {
            isFalling = true;
            isOnLog = false;
            velocityY = 0f;
        }
    }

    private void ApplyFall()
    {
        velocityY -= gravity * Time.deltaTime;
        velocityY = Mathf.Max(velocityY, -maxFallSpeed);
        transform.position += Vector3.up * velocityY * Time.deltaTime;
    }

    private void CheckFallDeath()
    {
        if (deathTriggered) return;
        if (transform.position.y < deathYThreshold) TriggerFallDeath(); // 獨立為摔落判定
    }

    // --- 拆分出兩種不同的死法觸發 ---
    private void TriggerHitDeath()
    {
        if (deathTriggered) return;
        deathTriggered = true;
        HinaCrossyRoadGameController.Instance.GameOver(CRH_GameResult.HitByCar);
    }

    private void TriggerFallDeath()
    {
        if (deathTriggered) return;
        deathTriggered = true;
        HinaCrossyRoadGameController.Instance.GameOver(CRH_GameResult.FallDeath);
    }

    private void KillMoveTween()
    {
        moveTween?.Kill();
        moveTween = null;
    }
}
