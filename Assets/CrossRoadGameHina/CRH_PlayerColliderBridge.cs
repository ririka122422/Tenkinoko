using UnityEngine;

/// <summary>
/// 掛在 PlayerCollider (子物件) 上的碰撞偵測器
/// 因為 Unity 的 Trigger 事件不會從子物件冒泡到父物件
/// 所以必須在這裡獨立偵測，再呼叫父物件的邏輯
/// </summary>
public class CRH_PlayerColliderBridge : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        var ctrl = CRH_HinaController.Instance;
        if (ctrl == null || ctrl.isGameFinish) return;

        ctrl.OnChildTriggerEnter(other);
    }
    /*
    private void OnTriggerExit(Collider other)
    {
        var ctrl = CRH_HinaController.Instance;
        if (ctrl == null || ctrl.isGameFinish) return;

        ctrl.OnChildTriggerExit(other);
    }*/
}
