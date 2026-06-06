using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// RenderTexture 點擊處理器
/// 將點擊位置換算為玩家移動方向，傳給 HinaController
/// 前進方向 = Z-（Vector3.back）
/// </summary>
public class CRH_RenderTextureClickHandler : MonoBehaviour, IPointerClickHandler
{
    [Header("設定")]
    [Tooltip("對應 RenderTexture 的遊戲攝影機")]
    public Camera gameCamera;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (CRH_HinaController.Instance == null) return;

        RectTransform rectTransform = GetComponent<RectTransform>();

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint))
            return;

        // 轉換為 0~1 Viewport 座標
        float normalizedX = (localPoint.x - rectTransform.rect.x) / rectTransform.rect.width;
        float normalizedY = (localPoint.y - rectTransform.rect.y) / rectTransform.rect.height;
        Vector2 viewportPoint = new Vector2(normalizedX, normalizedY);

        // 從攝影機發出射線
        Ray ray = gameCamera.ViewportPointToRay(viewportPoint);

        // 地面平面（玩家 Y 高度）
        Vector3 playerPos = CRH_HinaController.Instance.transform.position;
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, playerPos.y, 0f));

        if (!groundPlane.Raycast(ray, out float enterDistance)) return;

        Vector3 hitPoint = ray.GetPoint(enterDistance);
        CalculateMoveDirection(hitPoint, playerPos);
    }

    private void CalculateMoveDirection(Vector3 hitPoint, Vector3 playerPos)
    {
        Vector3 direction = hitPoint - playerPos;
        direction.y = 0f;

        // 點擊距離太近，忽略
        if (direction.magnitude < 0.5f) return;

        Vector3 moveDir;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.z))
        {
            // 左右移動
            moveDir = direction.x > 0f ? Vector3.right : Vector3.left;
        }
        else
        {
            // 前後移動
            // 前進方向是 Z-（Vector3.back），後退是 Z+（Vector3.forward）
            moveDir = direction.z < 0f ? Vector3.back : Vector3.forward;
        }

        CRH_HinaController.Instance.ReceiveMouseInput(moveDir);
    }
}
