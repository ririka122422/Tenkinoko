using System.Collections;
using UnityEngine;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance;

    // 新增：判斷遊戲是否已經進入結局狀態
    public bool IsEndingTriggered { get; private set; } = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// 觸發結局的進入點 (提供給 Coroutine 內部呼叫)
    /// </summary>
    public IEnumerator TriggerEndingCoroutine(EndingType endingType)
    {
        // 💡 提供給 Coroutine 的接口也需要安全鎖
        if (IsEndingTriggered) yield break;
        IsEndingTriggered = true;

        Debug.Log($"!!! 觸發結局：{endingType} !!!");
        yield return PlayEndingRoutine(endingType);
    }
    private IEnumerator PlayEndingRoutine(EndingType endingType)
    {
        LocationManager.Instance.SetActiveMapInteractable(false);

        switch (endingType)
        {
            case EndingType.MeetKaoruTooFast:
                yield return DialogManager.Instance.PlayScenario("事件：勇闖禁區"); 
                yield return GameController.Instance.PlayDynamicDialog(
                    "勇闖禁區",
                    new DynamicDialogLine("OS", "【BAD END：勇闖禁區】")
                );
                break;
            case EndingType.Bad_NoLove:
                yield return GameController.Instance.PlayDynamicDialog(
                    "沒愛了",
                    new DynamicDialogLine("霏那", "我受夠了...我們還是算了吧。"),
                    new DynamicDialogLine("OS", "【BAD END：沒愛了】\n霏那收拾行李離開了，你的世界只剩下無盡的雨...")
                );
                break;

            case EndingType.Bad_TaipeiFlooded:
                yield return GameController.Instance.PlayDynamicDialog(
                    "市沉大海",
                    new DynamicDialogLine("OS", "水位突破了臨界點，防洪系統全面崩潰..."),
                    new DynamicDialogLine("OS", "【BAD END：台北被淹】\n整座城市沉入了水底。")
                );
                break;

            case EndingType.Good_TaipeiRestored:
                if (Hina.Instance != null && Hina.Instance.Favorability >= 80)
                    yield return GameController.Instance.PlayScenario("霏那歸來");
                else
                    yield return GameController.Instance.PlayScenario("逃出生天");
                break;


            case EndingType.True_FavorabilityMax:
                yield return GameController.Instance.PlayScenario("結局：霏那離去");
                //經過一番努力終於恢復正常了，而且跟霏那一起住了。
                break;

            case EndingType.Good_HinaLeaves:
                yield return GameController.Instance.PlayScenario("結局：霏那離去");
                break;






            case EndingType.Bad_ThreeColorBeans:
                yield return GameController.Instance.PlayDynamicDialog(
                    "魔豆",
                    new DynamicDialogLine("OS", "你吃下了這份三色豆...突然感覺視線模糊..."),
                    new DynamicDialogLine("OS", "【BAD END：小朋友最愛的餐點】\n這份三色豆的威力超乎想像，你失去了意識。")
                );
                break;

            default:
                yield return GameController.Instance.PlayDynamicDialog(
                    $"未製作結局：{endingType}",
                    new DynamicDialogLine("OS", $"【END：{endingType}】觸發此結局劇情尚未製作"),
                    new DynamicDialogLine("OS", "即將返回主畫面...")
                );
                break;

        }

        Debug.Log("返回主畫面");
        SceneController.Instance.GoToStartMenu();
        yield return new WaitForSeconds(5);
    }
}

public enum EndingType
{
    None,                // 空值

    MeetKaoruTooFast,    // 勇闖禁區
    Bad_NoLove,          // 沒愛了 (好感 < 0)

    Bad_TaipeiFlooded,   // 台北被淹
    Good_TaipeiRestored, // 台北恢復正常
    True_FavorabilityMax, // 好感度結局
    Good_HinaLeaves,      // 快速體驗版：第5天霏那離去

    // --- BAD ENDS ---
    Bad_TaipeiDried,     // 台北乾掉
    Bad_CarAccident,     // 被車撞死
    Bad_Starved,         // 餓死
    Bad_GreatRockWall,   // 大岩壁 (曠課)
    Bad_Hentai,          // 羞恥超時
    Bad_ThreeColorBeans, // 小朋友最愛的餐點

    // --- TRUE ENDS ---
}
