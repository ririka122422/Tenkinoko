using UnityEngine;
using UnityEngine.EventSystems;

// 實作 IPointerClickHandler 介面來接收 UI 點擊事件
public class RenderTextureClickHandler : MonoBehaviour, IPointerClickHandler
{
    [Header("設定")]
    [Tooltip("負責渲染 RenderTexture 的那台實體攝影機")]
    public Camera gameCamera;

    public void OnPointerClick(PointerEventData eventData)
    {
        // 確保玩家已經存在
        if (CR_PlayerController.Instance == null) return;

        RectTransform rectTransform = GetComponent<RectTransform>();

        // 1. 將螢幕點擊座標轉換為這個 UI RectTransform 內的區域座標
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
        {
            // 2. 將區域座標轉換為 0 ~ 1 之間的比例 (Viewport 座標)
            // 這樣可以無視 UI Pivot 的設定，精確算出點擊在畫面上的相對位置
            float normalizedX = (localPoint.x - rectTransform.rect.x) / rectTransform.rect.width;
            float normalizedY = (localPoint.y - rectTransform.rect.y) / rectTransform.rect.height;
            Vector2 viewportPoint = new Vector2(normalizedX, normalizedY);

            // 3. 讓遊戲攝影機發射一條射線
            Ray ray = gameCamera.ViewportPointToRay(viewportPoint);

            // 4. 建立一個虛擬的「地板平面」(高度設為玩家當前的 Y 座標)
            Vector3 playerPos = CR_PlayerController.Instance.transform.position;
            Plane groundPlane = new Plane(Vector3.up, new Vector3(0, playerPos.y, 0));

            // 計算射線與地板平面的交點
            if (groundPlane.Raycast(ray, out float enterDistance))
            {
                // 取得 3D 世界中的點擊座標
                Vector3 hitPoint = ray.GetPoint(enterDistance);

                // 5. 計算點擊位置相對於玩家的方向
                CalculateMoveDirection(hitPoint, playerPos);
            }
        }
    }

    private void CalculateMoveDirection(Vector3 hitPoint, Vector3 playerPos)
    {
        // 算出從玩家指向點擊位置的向量，並忽略高度(Y軸)差異
        Vector3 direction = hitPoint - playerPos;
        direction.y = 0;

        // 如果點太近（例如點在玩家自己身上），就不移動
        if (direction.magnitude < 0.5f) return;

        Vector3 moveDir = Vector3.zero;

        // 判斷主要是 X 軸位移比較大，還是 Z 軸位移比較大 (決定是前後還是左右)
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.z))
        {
            // 左右移動
            moveDir = direction.x > 0 ? Vector3.right : Vector3.left;
        }
        else
        {
            // 前後移動
            moveDir = direction.z > 0 ? Vector3.forward : Vector3.back;
        }

        // 將計算好的方向傳送給玩家控制器
        CR_PlayerController.Instance.ReceiveMouseInput(moveDir);
    }
}