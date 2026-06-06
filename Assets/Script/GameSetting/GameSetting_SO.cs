using UnityEngine;

[CreateAssetMenu(fileName = "GameSetting_SO", menuName = "Scriptable Objects/GameSetting_SO")]
public class GameSetting_SO : ScriptableObject
{
    public float TypeSpeed = 0.05f; // �Ȭ�0.02f - 0.12f

    public int BgmMasterVolum = 10; // �Ȭ�0-100
    public int SfxMasterVolum = 10; // �Ȭ�0-100
    public int EnvMasterVolum = 30;

    public bool SafeMode = true;
}

