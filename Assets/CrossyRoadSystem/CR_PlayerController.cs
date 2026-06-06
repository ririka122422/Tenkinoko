using UnityEngine;
using DG.Tweening;
using System.Collections;
using TMPro;

public class CR_PlayerController : MonoBehaviour
{
    public static CR_PlayerController Instance;

    [Header("遊戲設定")]
    public GameObject PlayerCollider;
    public bool isGameFinish;

    [Header("狀態與回饋 UI")]
    public TMP_Text feedbackText;
    [Tooltip("鎖定文字的旋轉角度，(90, 0, 0) 通常代表平躺且頭朝 Z+")]
    public Vector3 textFixedRotation = new Vector3(90, 0, 0);
    public bool isStunned = false;
    public bool isInvincible = false;

    [Header("移動設定")]
    public float gridSize = 1f;
    public float jumpDuration = 0.15f;
    public float jumpPower = 0.5f;
    public LayerMask obstacleLayer;

    private bool isMoving = false;
    private Vector3 queuedDirection = Vector3.zero;

    [Header("天氣影響變數")]
    private int stepsPerSP = 15;
    public bool isSlipEnabled = false;
    private int jumpCount = 0;

    // ==========================================
    // 【新增】導航箭頭設定
    // ==========================================
    [Header("導航箭頭設定")]
    public GameObject arrowIndicator;      // 箭頭的 GameObject
    public float arrowRadius = 1.2f;       // 箭頭環繞玩家的半徑距離
    public float arrivalDistance = 1.5f;   // 判定為「到達」的距離 (預設 1.5 格寬容值)
    public float arrowHeightOffset = 0.5f; // 箭頭的浮空高度，避免插在地板裡

    private Transform currentTarget = null; // 目前的目標位置
    // ==========================================

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Active()
    {
        isGameFinish = false;
        PlayerCollider.SetActive(true);
        if (feedbackText != null) feedbackText.gameObject.SetActive(false);
    }

    public void EndGame()
    {
        isGameFinish = true;
        PlayerCollider.SetActive(false);
    }

    public void SetWeatherEffect(int steps, bool enableSlip)
    {
        stepsPerSP = steps;
        isSlipEnabled = enableSlip;
        jumpCount = 0;
    }

    // ==========================================
    // 【新增】設定導航目標的方法
    // 傳入目標 Transform 開啟導航，傳入 null 則關閉
    // ==========================================
    public void SetArrowTarget(Transform target)
    {
        currentTarget = target;

        if (target != null)
        {
            arrowIndicator.SetActive(target != null);
        }
        else
        {
            arrowIndicator.SetActive(false);
        }
    }

    public void ShowFeedback(string message, float duration)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.gameObject.SetActive(true);

            feedbackText.DOKill();
            feedbackText.color = new Color(feedbackText.color.r, feedbackText.color.g, feedbackText.color.b, 1f);

            feedbackText.DOFade(0f, 0.2f).SetDelay(duration).OnComplete(() =>
            {
                feedbackText.gameObject.SetActive(false);
            });
        }
    }

    public void TriggerStunAndInvincible(float duration)
    {
        isStunned = true;
        isInvincible = true;
        queuedDirection = Vector3.zero;

        StopCoroutine("StunRoutine");
        StartCoroutine(StunRoutine(duration));
    }

    public void TriggerStunOnly(float duration)
    {
        isStunned = true;
        queuedDirection = Vector3.zero;

        StopCoroutine("StunRoutine");
        StartCoroutine(StunRoutine(duration));
    }

    private IEnumerator StunRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        isStunned = false;
        isInvincible = false;
    }

    void Update()
    {
        if (isGameFinish || isStunned) return;
        GetPlayerMove();
    }

    void LateUpdate()
    {
        if (feedbackText != null && feedbackText.gameObject.activeSelf)
        {
            // 將文字的世界旋轉鎖定為指定的絕對角度，不隨玩家旋轉
            feedbackText.transform.rotation = Quaternion.Euler(textFixedRotation);
        }

        // 【新增】每幀更新箭頭位置與判定距離
        UpdateArrow();
    }

    // ==========================================
    // 【新增】箭頭邏輯更新
    // ==========================================
    private void UpdateArrow()
    {
        // 如果沒有目標，或是箭頭沒設定/沒開啟，就不執行
        if (currentTarget == null || arrowIndicator == null || !arrowIndicator.activeSelf) return;

        // 1. 計算方向 (忽略 Y 軸高度差，讓箭頭保持水平環繞)
        Vector3 directionToTarget = currentTarget.position - transform.position;
        directionToTarget.y = 0;

        float distance = directionToTarget.magnitude;

        // 2. 判斷是否到達目的地 (距離小於等於設定值)
        if (distance <= arrivalDistance)
        {
            OnArrivedAtTarget();
            return;
        }

        // 3. 更新箭頭位置與旋轉
        if (directionToTarget != Vector3.zero)
        {
            Vector3 normalizedDir = directionToTarget.normalized;

            // 計算箭頭座標：玩家中心點 + (方向 * 半徑) + 浮空高度
            Vector3 arrowPos = transform.position + (normalizedDir * arrowRadius) + (Vector3.up * arrowHeightOffset);
            arrowIndicator.transform.position = arrowPos;

            // 讓箭頭看向目標方向
            arrowIndicator.transform.rotation = Quaternion.LookRotation(normalizedDir);
        }
    }

    // ==========================================
    // 【新增】到達目的地的觸發事件
    // ==========================================
    private void OnArrivedAtTarget()
    {
        Debug.Log("已到達目的地！");

        // 【修改】呼叫 GameController 統一清除目標，這樣地點頭上的箭頭也會一起關閉
        CrossyRoadGameController.Instance.ClearArrowTarget();

        // 顯示到達文字回饋
        ShowFeedback("到達目的地！", 1.5f);

        // TODO: 其他功能
    }

    // 【新增】提供給滑鼠/觸控點擊調用的移動接口
    public void ReceiveMouseInput(Vector3 inputDir)
    {
        if (isGameFinish || isStunned) return;

        if (inputDir != Vector3.zero)
        {
            if (!isMoving) AttemptMove(inputDir);
            else queuedDirection = inputDir;
        }
    }
    public void GetPlayerMove()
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

    public void SetPosistion(CR_Location location)
    {
        gameObject.transform.position = location.OutDoorLocation.position;
    }
    public void SetPosistion(Transform location)
    {
        gameObject.transform.position = location.position;
    }
    
    // 在 CR_PlayerController.cs 找到 SetPosistion 的地方，新增這個多載：
    public void SetPosistion(Vector3 pos)
    {
        gameObject.transform.position = pos;
    }

    void AttemptMove(Vector3 direction)
    {
        int jumpDistanceMultiplier = 1;

        if (isSlipEnabled)
        {
            int rand = Random.Range(0, 100);
            if (rand < 5)
            {
                ShowFeedback("打滑！", 0.3f);
                TriggerStunOnly(0.5f);

                bool slipForward = Random.Range(0, 2) == 0;
                jumpDistanceMultiplier = slipForward ? 2 : 0;
            }
        }

        Vector3 targetPos = transform.position + (direction * gridSize * jumpDistanceMultiplier);

        bool hitObstacle = false;
        if (jumpDistanceMultiplier > 0)
        {
            hitObstacle = Physics.Raycast(transform.position + Vector3.up * 0.1f, direction, gridSize * jumpDistanceMultiplier, obstacleLayer);
        }

        if (!hitObstacle)
        {
            isMoving = true;
            queuedDirection = Vector3.zero;

            if (jumpDistanceMultiplier > 0) transform.DOLookAt(targetPos, jumpDuration * 0.5f);

            transform.DOJump(targetPos, jumpPower, 1, jumpDuration)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    isMoving = false;
                    OnSuccessfulJump();

                    if (queuedDirection != Vector3.zero && !isStunned)
                    {
                        AttemptMove(queuedDirection);
                    }
                });
        }
        else
        {
            queuedDirection = Vector3.zero;
        }
    }

    public void OnSuccessfulJump()
    {
        jumpCount++;
        if (jumpCount >= stepsPerSP)
        {
            jumpCount = 0;
            ConsumeSP();//已暫停扣體力
        }
    }

    private void ConsumeSP()
    {
        /*
        Player.Instance.add_SP(-1);
        if (Player.Instance.SP <= 0)
        {
            Accident spAccident = new RunOutOfSpAccident();
            spAccident.AccidentEvent();
        }*/
    }
}