using UnityEngine;

public class CR_Corner : MonoBehaviour
{
    [Header("哪些方向駛來的車可以讀取這個路口？")]
    [Tooltip("打勾代表允許該方向駛來的車輛讀取轉彎規則")]
    public bool allowNorthbound = true; // 往北開的車 (Z+)
    public bool allowSouthbound = true; // 往南開的車 (Z-)
    public bool allowEastbound = true;  // 往東開的車 (X+)
    public bool allowWestbound = true;  // 往西開的車 (X-)

    [Header("允許的轉彎動作 (機率性轉彎)")]
    public bool allowLeftTurn = true;
    public bool allowRightTurn = true;

    [Header("【最高優先】強制動線 (只能勾選一項)")]
    [Tooltip("勾選後車輛必走此方向。若勾選超過一項，此路口將直接失效！")]
    public bool forceLeftTurn = false;
    public bool forceRightTurn = false;
    public bool forceStraight = false;

    /// <summary>
    /// 檢查強制轉彎的設定是否合法 (只能勾選 0 個或 1 個)
    /// </summary>
    public bool IsValid()
    {
        int forceCount = 0;
        if (forceLeftTurn) forceCount++;
        if (forceRightTurn) forceCount++;
        if (forceStraight) forceCount++;

        return forceCount <= 1; // 小於等於 1 代表設定合法
    }

    // ==========================================
    // 編輯器視覺化輔助
    // ==========================================
    private void OnDrawGizmos()
    {
        Vector3 center = transform.position + Vector3.up * 0.2f;

        // 如果設定不合法 (勾選超過一個強制轉向)，畫出醒目的紅色實心方塊作為警告
        if (!IsValid())
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.8f);
            Gizmos.DrawCube(center, Vector3.one * 0.8f);
            return; // 終止畫線，不顯示任何動線
        }

        // 畫一個半透明的橘色圓球標示轉角中心
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawSphere(center, 0.4f);

        // 根據打勾的狀態，分別畫出對應的動線
        if (allowNorthbound) DrawPathsForDirection(center, Vector3.forward);
        if (allowSouthbound) DrawPathsForDirection(center, Vector3.back);
        if (allowEastbound) DrawPathsForDirection(center, Vector3.right);
        if (allowWestbound) DrawPathsForDirection(center, Vector3.left);
    }

    private void DrawPathsForDirection(Vector3 center, Vector3 incomingDir)
    {
        bool hasForcedPath = forceLeftTurn || forceRightTurn || forceStraight;

        if (hasForcedPath)
        {
            // 【強制模式】畫出藍色直行及被勾選的那條紅色強制動線
            DrawStraightPath(center, incomingDir, Color.cyan);
            if (forceStraight) DrawStraightPath(center, incomingDir, Color.red);
            if (forceLeftTurn) DrawTurnPath(center, incomingDir, -90f, Color.red);
            if (forceRightTurn) DrawTurnPath(center, incomingDir, 90f, Color.red);
        }
        else
        {
            // 【一般模式】畫出原本的藍色直行與綠色轉彎線
            DrawStraightPath(center, incomingDir, Color.cyan);
            if (allowLeftTurn) DrawTurnPath(center, incomingDir, -90f, Color.green);
            if (allowRightTurn) DrawTurnPath(center, incomingDir, 90f, Color.green);
        }
    }

    /// <summary>
    /// 畫出貫穿路口的直行動線
    /// </summary>
    private void DrawStraightPath(Vector3 center, Vector3 incomingDir, Color lineColor)
    {
        Vector3 startPos = center - incomingDir * 1.5f; // 車輛駛入點
        Vector3 endPos = center + incomingDir * 1.5f;   // 車輛駛出點

        Gizmos.color = lineColor;
        Gizmos.DrawLine(startPos, endPos);

        // 畫直行箭頭
        Vector3 rightArrow = Quaternion.Euler(0, 150, 0) * incomingDir;
        Vector3 leftArrow = Quaternion.Euler(0, -150, 0) * incomingDir;
        Gizmos.DrawLine(endPos, endPos + rightArrow * 0.4f);
        Gizmos.DrawLine(endPos, endPos + leftArrow * 0.4f);
    }

    /// <summary>
    /// 畫出從路口中心折出去的轉彎動線
    /// </summary>
    private void DrawTurnPath(Vector3 center, Vector3 incomingDir, float turnAngle, Color lineColor)
    {
        Vector3 exitDir = Quaternion.Euler(0, turnAngle, 0) * incomingDir;
        Vector3 endPos = center + exitDir * 1.3f;

        Gizmos.color = lineColor;
        Gizmos.DrawLine(center, endPos);

        // 畫轉彎箭頭
        Vector3 rightArrow = Quaternion.Euler(0, 150, 0) * exitDir;
        Vector3 leftArrow = Quaternion.Euler(0, -150, 0) * exitDir;
        Gizmos.DrawLine(endPos, endPos + rightArrow * 0.4f);
        Gizmos.DrawLine(endPos, endPos + leftArrow * 0.4f);
    }
}