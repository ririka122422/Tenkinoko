using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Vehicle : CR_RoadObject
{
    /*
    [Header("載具特有設定")]
    public float safeDistance = 1.5f; // 與前車保持的距離 (大約一格多一點)
    public LayerMask vehicleLayer;    // 偵測前車的圖層

    protected override void Update()
    {
        CheckFrontDistance();
        base.Update(); // 執行父類別的移動邏輯
    }

    private void CheckFrontDistance()
    {
        // 發射射線偵測正前方是否有其他車輛
        // 射線起點稍微抬高，避免打到地板
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(origin, currentDirection, out RaycastHit hit, safeDistance, vehicleLayer))
        {
            canMove = false; // 距離太近，煞車
        }
        else
        {
            canMove = true;  // 前方暢通，繼續走
        }
    }

    // 處理紅綠燈等 Trigger 互動
    private void OnTriggerStay(Collider other)
    {
        // 假設你在紅綠燈路口放了一個 BoxCollider(IsTrigger) 加上 RedLight 標籤
        if (other.CompareTag("RedArea"))
        {
            canMove = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RedArea"))
        {
            canMove = true; // 綠燈時 RedLight 的 Collider 可能會被 disable，車子就會繼續走
        }
        if (other.CompareTag("DespawnZone")) // 地圖邊界放一個隱形的 Trigger
        {
            CR_ObjectPoolManager.Instance.ReturnToPool(poolKey, gameObject);
        }
    }*/
}
