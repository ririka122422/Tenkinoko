using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SceneTransitionType
{
    LoadingFadein,
    LoadingFadeOut,
    BlackFadein,
    BlackFadeOut,
    WhiteFadeIn,
    WhiteFadeOut
}

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private GameObject RootCanvas;
    [SerializeField] private CanvasGroup CanvasGroup;
    [SerializeField] private Animator Animator;

    [System.Serializable]
    public struct TransitionData
    {
        public SceneTransitionType Type;
        public AnimationClip Clip;
        [Tooltip("轉場動畫開始時，是否要阻擋玩家點擊？")]
        public bool isEnterBlockInteraction;
        [Tooltip("轉場動畫結束後，是否要保持阻擋玩家點擊？")]
        public bool isFinishBlockInteraction;
    }

    [Header("轉場動畫設定")]
    [SerializeField] private List<TransitionData> transitionList = new List<TransitionData>();

    [SerializeField] private string baseClipName = "BaseTransition";

    private AnimatorOverrideController overrideController;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            overrideController = new AnimatorOverrideController(Animator.runtimeAnimatorController);
            Animator.runtimeAnimatorController = overrideController;
        }
        else
        {
            Destroy(gameObject);
        }
        RootCanvas.SetActive(true);
    }

    public IEnumerator PlayTransition(SceneTransitionType type)
    {
        // 1. 取得完整的 TransitionData，這樣才能讀取到你的阻擋設定
        if (!TryGetTransitionData(type, out TransitionData data))
        {
            Debug.LogError($"找不到 {type} 對應的轉場設定！請檢查 Inspector 設定。");
            yield break; // 找不到就不執行
        }

        AnimationClip targetClip = data.Clip;
        if (targetClip == null)
        {
            Debug.LogError($"{type} 的動畫片段沒有設定！");
            yield break;
        }

        // 2. 轉場開始：根據設定決定是否阻擋玩家點擊畫面
        CanvasGroup.blocksRaycasts = data.isEnterBlockInteraction;

        // 核心：把基礎動畫片段，覆寫(Overwrite)成目標動畫片段
        overrideController[baseClipName] = targetClip;

        // 強制從頭播放那個狀態
        Animator.Play("PlayTransition", 0, 0f);

        // 等待動畫播放完畢
        yield return new WaitForSeconds(targetClip.length);

        // 3. 轉場結束：根據設定決定是否解除阻擋
        CanvasGroup.blocksRaycasts = data.isFinishBlockInteraction;
    }

    // 輔助方法：改成回傳 bool，並透過 out 參數把整個結構傳出來
    private bool TryGetTransitionData(SceneTransitionType type, out TransitionData transitionData)
    {
        foreach (var data in transitionList)
        {
            if (data.Type == type)
            {
                transitionData = data;
                return true;
            }
        }

        transitionData = default;
        return false;
    }
}