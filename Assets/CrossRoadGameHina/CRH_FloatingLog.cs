using UnityEngine;

/// <summary>
/// 浮木 / 荷葉 - 修復版
/// 負責在 Update 中推動玩家
/// </summary>
public class CRH_FloatingLog : MonoBehaviour
{
    [Header("浮木表面高度偏移")]
    [Tooltip("可微調玩家站在浮木上的高度")]
    public float topSurfaceOffsetY = 0.5f;

    private CRH_Spawner mySpawner;
    private float moveSpeed;
    private Vector3 moveDirection;

    private bool isCarryingPlayer = false;
    private CRH_HinaController carriedPlayer = null;

    public void Initialize(CRH_Spawner spawner, float speed)
    {
        mySpawner = spawner;
        moveSpeed = speed;
        moveDirection = spawner.transform.forward;
        isCarryingPlayer = false;
        carriedPlayer = null;
    }

    /// <summary>
    /// 當玩家 Controller 確認踩在上面時主動呼叫
    /// </summary>
    public void NotifyPlayerLanded(CRH_HinaController player, float surfaceY)
    {
        isCarryingPlayer = true;
        carriedPlayer = player;

        // 初始貼齊高度
        Vector3 p = carriedPlayer.transform.position;
        carriedPlayer.transform.position = new Vector3(p.x, transform.position.y + topSurfaceOffsetY, p.z);
    }

    void Update()
    {
        Vector3 delta = moveDirection * moveSpeed * Time.deltaTime;

        // 浮木本體移動
        transform.position += delta;

        // 如果攜帶玩家，同步位移
        if (isCarryingPlayer && carriedPlayer != null)
        {
            // 玩家如果跳走了 (isOnLog == false)，就解除綁定
            if (!carriedPlayer.isOnLog)
            {
                isCarryingPlayer = false;
                carriedPlayer = null;
                return;
            }

            // 同步玩家的 XZ，並保持 Y 高度鎖定
            float surfaceY = transform.position.y + topSurfaceOffsetY;
            Vector3 p = carriedPlayer.transform.position;

            carriedPlayer.transform.position = new Vector3(
                p.x + delta.x,
                surfaceY,
                p.z + delta.z
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tag_DespawnZone"))
        {
            RecycleSelf();
        }
    }

    public void RecycleSelf()
    {
        if (!gameObject.activeSelf) return; // 防止重複回收（同幀多次 OnTriggerEnter）

        if (isCarryingPlayer && carriedPlayer != null)
        {
            // 如果玩家還在上面且浮木被回收了，玩家會失去支撐自然墜落
            carriedPlayer.isOnLog = false;
            isCarryingPlayer = false;
            carriedPlayer = null;
        }

        if (mySpawner != null)
            mySpawner.ReturnObjectToPool(gameObject);
        else
            Destroy(gameObject);
    }
}