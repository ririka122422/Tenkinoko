using UnityEngine;

public class CRH_CameraFollow : MonoBehaviour
{
    [Header("跟隨目標")]
    public Transform target; // 在 Inspector 中把 Player 拖進來

    [Header("攝影機設定")]
    public Vector3 offset;   // 攝影機與玩家的相對距離 (例如 x: 10, y: 15, z: -10)
    public float smoothSpeed = 10f; // 鏡頭平滑跟隨的延遲感 (數值越大跟越緊)

    // 注意：攝影機的移動一定要寫在 LateUpdate，確保在玩家移動完之後才執行
    void LateUpdate()
    {
        if (target == null) return;

        // 核心邏輯：計算目標位置。
        // X 和 Z 跟隨玩家，但 Y 軸固定鎖死在 offset.y，這樣就不會跟著角色上下跳了！
        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            offset.y,
            target.position.z + offset.z
        );

        // 使用 Vector3.Lerp 讓攝影機平滑地滑行過去，而不是生硬地瞬間移動
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}