using UnityEngine;

public class CR_Roadblock : MonoBehaviour
{
    [Tooltip("如果勾選，這個路障將無視機率，必定出現 (例如關鍵卡點)")]
    public bool isAlwaysActive = false;

    public void Setup(float appearProbability)
    {
        if (isAlwaysActive)
        {
            gameObject.SetActive(true);
            return;
        }

        // 根據傳入的機率決定是否出現 (0~100)
        float rand = Random.Range(0f, 100f);
        gameObject.SetActive(rand <= appearProbability);
    }
}