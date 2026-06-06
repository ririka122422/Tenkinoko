using TMPro;
using UnityEngine;

public class CR_Location : MonoBehaviour, INavigableTarget
{
    [Header("UI設定")]
    [SerializeField] TMP_Text LocationName;

    [Header("地點資訊設定")]
    public Transform OutDoorLocation;
    public Transform EnterTrigger;
    public GameObject LocationCanva;
    public string buildingName = "地點名稱";
    public string buildingDescription = "地點描述";
    public GameObject HintArrow;

    [Header("視覺小說場景設定")]
    public LocationType TargetLocation ; // 要切換回去的場景名稱

    public void Initilize()
    {
        ToggleInfoUI(false);
        HideLocationHintArrow();
        LocationName.text = $"{buildingName}";
    }

    // 當玩家進入或離開大碰撞箱時，子物件會呼叫這個方法
    public void ToggleInfoUI(bool show)
    {
        LocationCanva.SetActive(show);
    }

    // 當玩家精準踩上小碰撞箱時，子物件會呼叫這個方法
    public void EnterBuilding()
    {
        CrossyRoadGameController.Instance.EnterLocation(TargetLocation);
    }

    public Transform SetAtArrowTarget()
    {
        return EnterTrigger.transform;
    }


    // 實作介面方法：回傳導航目標座標
    public Transform GetTargetTransform()
    {
        return EnterTrigger.transform;
    }

    public void ShowLocationHintArrow()
    {
        if (HintArrow != null) HintArrow.SetActive(true);
    }

    public void HideLocationHintArrow() // 修正錯字
    {
        if (HintArrow != null) HintArrow.SetActive(false);
    }
}