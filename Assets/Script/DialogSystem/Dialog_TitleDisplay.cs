using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Dialog_TitleDisplay : MonoBehaviour
{
    [Header("UI 元件")]
    [SerializeField] GameObject Panel;
    [SerializeField] private TextMeshProUGUI textComponent;
    [SerializeField] private Animator animator;

    [Header("動畫系統設定")]
    // 1. Animator 中預設的空動畫 (佔位符)
    [SerializeField] private AnimationClip defaultClip;

    // 2. 所有標題相關的動畫 (例如: "Title_FadeIn", "Title_FullScene", "Title_ChapterStart")
    [SerializeField] private List<AnimationClip> animationClips;

    // 動畫查詢字典
    private Dictionary<string, AnimationClip> clipDictionary = new Dictionary<string, AnimationClip>();
    private AnimatorOverrideController overrideController;

    private void Awake()
    {
        // 建立字典
        foreach (var clip in animationClips)
        {
            if (clip != null && !clipDictionary.ContainsKey(clip.name))
            {
                clipDictionary.Add(clip.name, clip);
            }
        }

        // 初始化 OverrideController
        if (animator != null)
        {
            overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
            animator.runtimeAnimatorController = overrideController;
        }
    }

    /// <summary>
    /// 統一播放標題動畫的方法
    /// </summary>
    /// <param name="animeName">動畫片段名稱 (需在 List 中)</param>
    /// <param name="content">顯示的文字</param>
    /// <param name="isInstant">是否瞬間完成 (用於 Skip 或讀檔)</param>
    public void PlayTitle(string animeName, string content, bool isInstant)
    {
        Panel.SetActive(true);

        // 1. 設定文字
        if (textComponent != null)
        {
            textComponent.text = content;
        }

        // 2. 播放動畫
        if (clipDictionary.TryGetValue(animeName, out AnimationClip clipToPlay))
        {
            // 替換動畫片段
            overrideController[defaultClip.name] = clipToPlay;

            if (isInstant)
            {
                // 如果是 Skip 模式或讀檔，直接跳到動畫最後一幀
                // "Show" 是 Animator 中的 State 名稱，請確保與下方設定一致
                animator.Play("Empty", 0, 1.0f);
            }
            else
            {
                // 正常播放
                animator.Play("Empty", 0, 0f);
            }
        }
        else
        {
            if (isInstant) animator.Play("Show", 0, 1.0f);
        }
    }

    public void Hide()
    {
        Panel.SetActive(false);
    }
}