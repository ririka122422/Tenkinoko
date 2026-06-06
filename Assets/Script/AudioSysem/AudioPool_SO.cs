using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioPool_SO", menuName = "Scriptable Objects/AudioPool_SO")]
public class AudioPool_SO : ScriptableObject
{
    [Header("BGM List")]
    [SerializeField] List<BGM_SO> bgmList;

    [Header("SFX Clips")]
    public AudioClip Sfx_Click;
    public AudioClip Sfx_Hover;     // <--- 請確認這裡有東西
    public AudioClip Sfx_Default;
    public AudioClip Sfx_Load;
    public AudioClip Sfx_Pop;
    public AudioClip Sfx_Save;
    public AudioClip Sfx_Transition;

    public AudioClip Sfx_DoorBell;
    public AudioClip Sfx_Enter_ConvenienceStore;
    public AudioClip Sfx_PayMoney;
    public AudioClip Sfx_OpenDoor;
    public AudioClip Sfx_CloseDoor;

    public AudioClip Sfx_Thunder;
    public AudioClip Sfx_Wind;
    public AudioClip Sfx_Bird;

    [Header("Environment Clips")]
    public AudioClip Evm_Rain_OutSide;
    public AudioClip Evm_Rain_InSide;
    public AudioClip Evm_Sunny;
    public AudioClip Evm_Null;

    private Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();
    private bool isCacheInitialized = false;

    public BGM_SO GetBgm(string bgmName)
    {
        BGM_SO result = bgmList.Find(x => x.BgmDisplayName == bgmName);
        if (result == null) Debug.LogWarning($"AudioPool: 找不到 BGM [{bgmName}]");
        return result;
    }

    public AudioClip GetAudioClip(string clipName)
    {
        if (!isCacheInitialized) InitializeCache();

        if (clipCache.TryGetValue(clipName, out AudioClip clip))
        {
            return clip;
        }

        // 這裡報錯代表字典裡沒有這個 Key
        Debug.LogWarning($"AudioPool: 找不到名為 [{clipName}] 的 AudioClip，請確認變數名稱是否正確，或是否在 Inspector 中忘了拉入音效。");
        return null;
    }

    private void InitializeCache()
    {
        clipCache.Clear();
        FieldInfo[] fields = this.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

        foreach (var field in fields)
        {
            if (field.FieldType == typeof(AudioClip))
            {
                AudioClip clip = field.GetValue(this) as AudioClip;

                // --- 除錯訊息 ---
                if (clip != null)
                {
                    if (!clipCache.ContainsKey(field.Name))
                    {
                        clipCache.Add(field.Name, clip);
                        // Debug.Log($"[O] 成功載入音效: {field.Name}"); // 如果想看載入了什麼可以取消註解
                    }
                }
                else
                {
                    // 這裡會告訴你哪個變數是空的！
                    Debug.LogWarning($"[X] 變數 [{field.Name}] 是空的 (None)！將無法透過字串播放。");
                }
                // ----------------
            }
        }
        isCacheInitialized = true;
        Debug.Log($"=== AudioPool 初始化完成，共載入 {clipCache.Count} 個音效 ===");
    }

    // 編輯器防呆：當你在 Inspector 改動數值時，強制重置快取
    private void OnValidate()
    {
        isCacheInitialized = false;
    }
}