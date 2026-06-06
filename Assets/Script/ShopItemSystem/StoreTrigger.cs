using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StoreTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("設定")]
    public Store myStoreData;
    private Button Button;
    private IStoreController controller;

    // [新增] 用來儲存資訊面板該去的位置
    private Transform myInfoTargetPos;

    // [修改] Init 接收 targetPos
    public void Init(IStoreController ctrl, Store data, Transform targetPos)
    {
        Button = GetComponent<Button>();
        controller = ctrl;
        myStoreData = data;
        myInfoTargetPos = targetPos; // 存下來

        // 假設你有擴充方法 BindAudio，如果沒有請註解掉
        // Button.BindAudio(); 
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (controller != null)
        {
            // [修改] 把位置傳給 Controller
            controller.OnStoreHoverEnter(myStoreData, myInfoTargetPos);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (controller != null)
        {
            controller.OnStoreHoverExit();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
        {
            controller.OnStoreClick(myStoreData);
        }
    }
}