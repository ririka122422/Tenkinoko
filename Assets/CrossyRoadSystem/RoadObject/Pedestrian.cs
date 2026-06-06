using UnityEngine;

public class Pedestrian : CR_RoadObject
{

    private void OnTriggerStay(Collider other)
    {
        // 假設你在紅綠燈路口放了一個 BoxCollider(IsTrigger) 加上 RedLight 標籤
        
    }
    // 當走到轉角 (你可以預先在場景的轉角鋪設隱形的 Corner Trigger)
    
}
