using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic; // 引用 List 和 Dictionary

public class Dialog_CharactorDisplay : MonoBehaviour
{
    [SerializeField] Image DiaplayImage;
    public Animator Animator;

    [Header("動畫系統設定")]
    // 1. 這是你在 Animator 視窗中那個預設的空動畫片段 (佔位符)
    [SerializeField] private AnimationClip defaultClip;

    // 2. 把所有這個角色會用到的動畫片段拉進這個 List
    [SerializeField] private List<AnimationClip> animationClips;

    // 用來快速查找動畫的字典
    private Dictionary<string, AnimationClip> clipDictionary = new Dictionary<string, AnimationClip>();
    private AnimatorOverrideController overrideController;

    private void Awake()
    {
        // 初始化：將 List 轉為 Dictionary 以便用字串(名稱)快速查找
        foreach (var clip in animationClips)
        {
            if (clip != null && !clipDictionary.ContainsKey(clip.name))
            {
                clipDictionary.Add(clip.name, clip);
            }
        }

        // 初始化 OverrideController
        // 我們基於原本的 runtimeAnimatorController 建立一個新的 Override 版本
        overrideController = new AnimatorOverrideController(Animator.runtimeAnimatorController);
        Animator.runtimeAnimatorController = overrideController;
    }

    public void SwichImage(Sprite sprite)
    {
        DiaplayImage.sprite = sprite;
    }

    // 修改此方法：使用 OverrideController 替換動畫並播放
    public void PlayAnime(string animeName)
    {
        // 1. 先確認字典裡有沒有這個名字的動畫
        if (clipDictionary.TryGetValue(animeName, out AnimationClip clipToPlay))
        {
            // 2. 核心邏輯：將 defaultClip (佔位符) 替換成目標動畫 (clipToPlay)
            // 語法是: overrideController["原本的Clip名稱"] = 新的Clip;
            overrideController[defaultClip.name] = clipToPlay;

            // 3. 強制 Animator 重新播放 "Action" 狀態 (這必須對應你在 Animator 裡的 State 名稱)
            // 參數說明: Play("State名稱", Layer層級, normalizedTime進度)
            // 設為 0f 代表從頭開始播
            Animator.Play("Empty", 0, 0f);
        }
        else
        {
            Debug.LogWarning($"[CharDisplay] 找不到名為 '{animeName}' 的動畫片段，請檢查 Inspector 是否有加入該動畫。");
        }
    }

    public void ShowImage()
    {
        DiaplayImage.gameObject.SetActive(true);
        DiaplayImage.color = Color.white;
    }
    public void HideImage()
    {
        DiaplayImage.gameObject.SetActive(false);
    }
    //退幕後
    public void BackUpImage()
    {
        DiaplayImage.color = Color.gray;
    }

    public void SetPosistion(int pos)
    {
        if (pos <= 1) pos = 1;
        else if (pos >= 9) pos = 9;

        gameObject.transform.position = new Vector3(1920 / 10 * pos, 250, 0);
    }

    public void SetScal(int value)
    {
        DiaplayImage.gameObject.transform.localScale = new Vector3(value, value, value);
    }
}