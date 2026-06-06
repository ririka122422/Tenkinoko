using UnityEngine;

public interface INavigableTarget
{
    Transform GetTargetTransform();
    void ShowLocationHintArrow();
    void HideLocationHintArrow();
}