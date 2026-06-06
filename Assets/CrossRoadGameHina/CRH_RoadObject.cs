using UnityEngine;

/// <summary>
/// 車輛 / 道路障礙物
/// 使用世界空間方向移動（由 Spawner 的 forward 決定），不受自身旋轉影響
/// </summary>
public class CRH_RoadObject : MonoBehaviour
{
    private CRH_Spawner mySpawner;
    private float moveSpeed;
    private Vector3 moveDirection; // 世界空間移動方向，Initialize 時從 Spawner 取得

    public void Initialize(CRH_Spawner spawner, float speed)
    {
        mySpawner     = spawner;
        moveSpeed     = speed;
        moveDirection = spawner.transform.forward;
    }

    void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tag_DespawnZone"))
        {
            RecycleSelf();
        }
    }

    public void RecycleSelf()
    {
        if (!gameObject.activeSelf) return;

        if (mySpawner != null)
            mySpawner.ReturnObjectToPool(gameObject);
        else
            Destroy(gameObject);
    }
}
