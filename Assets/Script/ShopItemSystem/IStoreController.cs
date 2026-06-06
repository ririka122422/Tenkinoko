using UnityEngine;

public interface IStoreController
{
    // [修改] 多傳入一個 Transform targetPos
    void OnStoreHoverEnter(Store store, Transform targetPos);
    void OnStoreHoverExit();
    void OnStoreClick(Store store);
}