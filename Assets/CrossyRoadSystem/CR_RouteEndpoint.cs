using UnityEngine;

public class CR_RouteEndpoint : MonoBehaviour
{
    [Header("終點設定")]
    [Tooltip("玩家碰到這個碰撞體後，會進入哪一個地點？")]
    public LocationType TargetLocation;

    private void OnTriggerEnter(Collider other)
    {
        // 確保只有 Tag 為 "Player" 的物件能觸發過關
        if (other.CompareTag("Player"))
        {
            Debug.Log($"抵達終點！準備進入: {TargetLocation}");
            // 呼叫控制器執行進入地點的流程
            CrossyRoadGameController.Instance.EnterLocation(TargetLocation);
        }
    }
}