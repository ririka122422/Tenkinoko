using UnityEngine;

[CreateAssetMenu(fileName = "BGM_SO", menuName = "Scriptable Objects/BGM_SO")]
public class BGM_SO : ScriptableObject
{
    public AudioClip AudioClip;
    public string BgmDisplayName;
    public float startTime;
}
