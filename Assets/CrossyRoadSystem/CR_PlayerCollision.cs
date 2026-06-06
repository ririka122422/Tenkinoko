using UnityEngine;

public class CR_PlayerCollision : MonoBehaviour
{
    public CR_PlayerController controller;

    void OnTriggerEnter(Collider other)
    {
        // 【新增】如果遊戲結束，或玩家處於無敵狀態，就不觸發任何碰撞意外
        if (controller.isGameFinish || controller.isInvincible) { return; }

        // ==========================================
        // 【新增】撿東西判定
        // ==========================================
        if (other.CompareTag("Tag_PickUp"))
        {
            CR_PickUpObj pickUpObj = other.GetComponent<CR_PickUpObj>();
            if (pickUpObj != null)
            {
                pickUpObj.OnPickedUp();
            }
            return; // 撿完東西就跳出，不需要往下檢查車禍
        }

        Accident currentAccident = null;

        if (other.CompareTag("Tag_Car"))
        {
            currentAccident = new CarCrashAccident();
        }
        /*
        else if (other.CompareTag("Tag_Scooter"))
        {
            currentAccident = new ScooterCrashAccident();
        }*/
        else if (other.CompareTag("Tag_Bike")) // 【新增】獨立腳踏車的判定
        {
            currentAccident = new BikeCrashAccident();
        }

        // 如果有發生意外，就執行該意外的具體效果
        if (currentAccident != null)
        {
            currentAccident.AccidentEvent();
        }
    }
}