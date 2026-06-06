using System.Collections.Generic;
using UnityEngine;

public class CRH_RowRandomizer : MonoBehaviour
{
    [Header("隨機顯示設定")]
    [Tooltip("把可能會顯示/隱藏的物件(障礙物、荷葉)拖曳到這裡")]
    public List<GameObject> targetObjects;

    [Tooltip("每個物件獨立判斷是否顯示的機率 (0=全不顯示, 100=全顯示)")]
    [Range(0, 100)]
    public int showProbability = 50;

    [Tooltip("是否確保至少有一個物件會顯示？(建議荷葉開啟，否則可能出現沒有荷葉過不去的情況)")]
    public bool guaranteeAtLeastOne = true;

    // 支援物件池：如果未來你的地圖改成回收重用，OnEnable 會再次打亂配置
    void OnEnable()
    {
        Randomize();
    }

    public void Randomize()
    {
        if (targetObjects == null || targetObjects.Count == 0) return;

        int activeCount = 0;

        foreach (var obj in targetObjects)
        {
            if (obj == null) continue;

            // 隨機擲骰子 (0~99)
            bool isShow = Random.Range(0, 100) < showProbability;
            obj.SetActive(isShow);

            if (isShow) activeCount++;
        }

        // 防呆機制：如果運氣太差全部都沒顯示，且要求至少一個
        if (guaranteeAtLeastOne && activeCount == 0)
        {
            int forceIndex = Random.Range(0, targetObjects.Count);
            if (targetObjects[forceIndex] != null)
            {
                targetObjects[forceIndex].SetActive(true);
            }
        }
    }
}