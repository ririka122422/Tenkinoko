using UnityEngine;

public class CR_RoadObject : MonoBehaviour
{
    public string poolKey;
    protected Vector3 currentDirection = Vector3.forward;

    [Header("速度與加減速設定")]
    public float minTargetSpeed = 3f;  // 【新增】最慢時速
    public float maxTargetSpeed = 7f;  // 【新增】最快時速
    public float acceleration = 10f;
    private float myTargetSpeed;       // 這台車被分配到的專屬時速
    private float currentSpeed = 0f;

    [Header("反應時間 (模擬人類)")]
    public float minReactionTime = 0.2f;
    public float maxReactionTime = 0.8f;
    private float myReactionTime;
    private float reactionTimer = 0f;
    private float perceivedTargetSpeed;
    private float actualTargetSpeed;

    [Header("防撞雷達設定")]
    public float raycastStartOffset = 1f;
    public float sensorDistance = 10f;
    public float minStopDistance = 0.5f; // 【新增】最激進的安全距離 (貼車尾)
    public float maxStopDistance = 3f;   // 【新增】最保守的安全距離 (離很遠)
    private float myStopDistance;        // 這台車被分配到的專屬安全距離
    public LayerMask obstacleLayer;

    [Header("轉彎與性格設定")]
    [Range(0f, 1f)] public float turnProbability = 0.5f;
    [Range(0f, 1f)] public float runRedLightProbability = 0.1f;

    // 狀態記錄
    private bool isRunningRedLight = false;
    private GameObject currentRedLight = null;
    public void Initilize()
    {
        currentDirection = transform.forward;
        currentSpeed = 0f;

        // 【新增】向 GameController 獲取當前難度的速度倍率
        float speedMultiplier = 1f;
        if (CrossyRoadGameController.Instance != null && CrossyRoadGameController.Instance.CurrentDifficultyConfig != null)
        {
            speedMultiplier = CrossyRoadGameController.Instance.CurrentDifficultyConfig.CarSpeedMultiplier;
        }

        // 【修改】將隨機出來的速度乘上倍率
        myTargetSpeed = Random.Range(minTargetSpeed, maxTargetSpeed) * speedMultiplier;

        myReactionTime = Random.Range(minReactionTime, maxReactionTime);
        myStopDistance = Random.Range(minStopDistance, maxStopDistance);

        actualTargetSpeed = myTargetSpeed;
        perceivedTargetSpeed = myTargetSpeed;

        isRunningRedLight = false;
        currentRedLight = null;
    }
    protected void Update()
    {
        float newTargetSpeed = CalculateTargetSpeed();

        if (Mathf.Abs(newTargetSpeed - actualTargetSpeed) > 0.1f)
        {
            actualTargetSpeed = newTargetSpeed;
            reactionTimer = myReactionTime;
        }

        if (reactionTimer > 0)
        {
            reactionTimer -= Time.deltaTime;
        }
        else
        {
            perceivedTargetSpeed = actualTargetSpeed;
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, perceivedTargetSpeed, acceleration * Time.deltaTime);
        transform.Translate(currentDirection * currentSpeed * Time.deltaTime, Space.World);
    }
    private float CalculateTargetSpeed()
    {
        Vector3 origin = transform.position + currentDirection * raycastStartOffset;

        if (Physics.Raycast(origin, currentDirection, out RaycastHit hit, sensorDistance, obstacleLayer))
        {
            GameObject hitObj = hit.collider.gameObject;

            // ==========================================
            // 1. 遇到紅綠燈的處理邏輯
            // ==========================================
            if (hitObj.CompareTag("Tag_RedLight"))
            {
                // 如果是第一次看到這個紅燈
                if (currentRedLight != hitObj)
                {
                    currentRedLight = hitObj;
                    // 擲骰子決定要不要闖紅燈
                    if (Random.value <= runRedLightProbability)
                    {
                        isRunningRedLight = true;
                        Debug.Log("碰！一台車決定無視紅燈加速！");
                    }
                    else
                    {
                        isRunningRedLight = false;
                    }
                }

                if (isRunningRedLight)
                {
                    // 決定闖紅燈：油門踩到底超速過去
                    return myTargetSpeed * 1.5f;
                }
                else
                {
                    // 【修復關鍵】：決定不闖紅燈，一掃到紅綠燈立刻把目標速度設為 0！
                    // 讓車子有充足的距離可以平滑煞車，不會滑過頭。
                    return 0f;
                }
            }

            // ==========================================
            // 2. 遇到其他障礙物 (前車) 的處理邏輯
            // ==========================================
            isRunningRedLight = false;
            currentRedLight = null;

            // 為了達成你希望的「機率性車禍」，我們讓車子在 (專屬安全距離 + 基礎煞車緩衝) 內才意識到要煞車。
            // 如果只用 myStopDistance (0.5~3)，因為距離太短，會變成 100% 每一台車都撞車。
            // 加上 3f 的緩衝後：反應快、安全距離長的人能順利煞住；反應慢、愛貼車尾的人就會因為煞不住而追撞！
            if (hit.distance <= myStopDistance + 3f)
            {
                return 0f;
            }
        }

        // 前方暢通
        currentRedLight = null;
        isRunningRedLight = false;
        return myTargetSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 【新增】判斷車輛互撞
        if (other.CompareTag("Tag_Car"))
        {
            // 利用 InstanceID 判斷，確保兩台車互撞時，只有 ID 較小的一方會執行事件宣告，避免印出兩次
            if (this.gameObject.GetInstanceID() < other.gameObject.GetInstanceID())
            {
                VehicleCollisionAccident crashEvent = new VehicleCollisionAccident(this, other.GetComponent<CR_RoadObject>());
                crashEvent.AccidentEvent();
            }
        }

        // --- 原本的路口與回收邏輯 ---
        if (other.CompareTag("Tag_Corner"))
        {
            CR_Corner corner = other.GetComponent<CR_Corner>();
            if (corner != null)
            {
                // ==========================================
                // 1. 檢查路口是否因為「重複勾選強制轉向」而失效
                // ==========================================
                if (!corner.IsValid())
                {
                    Debug.LogWarning($"【路口失效】 {corner.gameObject.name} 勾選了超過一項強制轉向！已忽略該路口。");
                    return; // 直接離開，視同沒有碰到路口，車子會繼續直走
                }

                // ==========================================
                // 2. 判斷我這台車是否被允許讀取這個路口
                // ==========================================
                bool isAllowed = false;

                if (currentDirection.z > 0.5f && corner.allowNorthbound) isAllowed = true;
                else if (currentDirection.z < -0.5f && corner.allowSouthbound) isAllowed = true;
                else if (currentDirection.x > 0.5f && corner.allowEastbound) isAllowed = true;
                else if (currentDirection.x < -0.5f && corner.allowWestbound) isAllowed = true;

                if (isAllowed)
                {
                    int turnAngle = 0;
                    bool willTurn = false;

                    // ==========================================
                    // 3. 判斷轉向 (強制轉彎優先級最高)
                    // ==========================================
                    if (corner.forceLeftTurn)
                    {
                        turnAngle = -90;
                        willTurn = true;
                    }
                    else if (corner.forceRightTurn)
                    {
                        turnAngle = 90;
                        willTurn = true;
                    }
                    else if (corner.forceStraight)
                    {
                        // 強制直走，直接返回，不執行下方轉彎邏輯
                        return;
                    }
                    else
                    {
                        // 沒有強制轉彎，退回一般機率轉彎邏輯
                        if (Random.value <= turnProbability)
                        {
                            if (corner.allowLeftTurn && !corner.allowRightTurn) turnAngle = -90;
                            else if (!corner.allowLeftTurn && corner.allowRightTurn) turnAngle = 90;
                            else if (corner.allowLeftTurn && corner.allowRightTurn) turnAngle = Random.value > 0.5f ? 90 : -90;
                            else return; // 如果機率中了但沒勾選左右轉，就不轉

                            willTurn = true;
                        }
                    }

                    // ==========================================
                    // 4. 執行轉彎與完美座標校正 (防偏離網格)
                    // ==========================================
                    if (willTurn)
                    {
                        transform.Rotate(0, turnAngle, 0);
                        currentDirection = transform.forward;

                        Vector3 alignedPos = transform.position;
                        Vector3 cornerCenter = corner.transform.position; // 取得路口的正中心點

                        // 將「沒有在前進的那條軸」強制鎖死在路口中心，「前進方向」四捨五入歸位
                        if (Mathf.Abs(currentDirection.x) > 0.5f)
                        {
                            alignedPos.z = cornerCenter.z;
                            alignedPos.x = Mathf.Round(alignedPos.x);
                        }
                        else if (Mathf.Abs(currentDirection.z) > 0.5f)
                        {
                            alignedPos.x = cornerCenter.x;
                            alignedPos.z = Mathf.Round(alignedPos.z);
                        }

                        transform.position = alignedPos;
                        currentSpeed *= 0.6f; // 轉彎微減速
                    }
                }
            }
        }

        if (other.CompareTag("Tag_DespawnZone"))
        {
            CR_ObjectPoolManager.Instance.ReturnToPool(poolKey, gameObject);
        }
    }

    public void RecycleSelf()
    {
        CR_ObjectPoolManager.Instance.ReturnToPool(poolKey, gameObject);
    }

    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position + transform.forward * raycastStartOffset;

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(origin, transform.forward * sensorDistance);

        // 紅線改為顯示這台車的最小與最大安全距離範圍
        Gizmos.color = Color.red;
        Gizmos.DrawRay(origin, transform.forward * maxStopDistance);
    }
}