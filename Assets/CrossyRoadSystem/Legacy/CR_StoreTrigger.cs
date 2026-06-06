using UnityEngine;

public class CR_StoreTrigger : MonoBehaviour
{

    public enum CR_TriggerType
    {
        InfoZone,  // 大碰撞箱：顯示資訊
        EnterZone  // 小碰撞箱：進入建築
    }

    [Header("區域設定")]
    public CR_TriggerType zoneType;
    public CR_Store StoreBuilding; // 把父物件拖進來

    private void OnTriggerEnter(Collider other)
    {
        // 確保只有玩家能觸發 (記得把玩家的 Tag 設為 Player)
        if (other.CompareTag("Player"))
        {
            if (zoneType == CR_TriggerType.InfoZone)
            {
                StoreBuilding.ToggleInfoUI(true);
            }
            else if (zoneType == CR_TriggerType.EnterZone)
            {
                StoreBuilding.EnterBuilding();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // 只有離開 InfoZone 時才需要隱藏 UI
        // (如果是進入 EnterZone，因為直接切換場景了，不需要特別處理 Exit)
        if (other.CompareTag("Player"))
        {
            if (zoneType == CR_TriggerType.InfoZone)
            {
                StoreBuilding.ToggleInfoUI(false);
            }
            else if (zoneType == CR_TriggerType.EnterZone)
            {
                StoreBuilding.ExitBuild();
            }
        }
    }

}
