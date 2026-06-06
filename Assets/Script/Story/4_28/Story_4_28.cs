using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Day_1_wakeUp : Story
{
    public Day_1_wakeUp() : base("初始起床", EventKey.ArriveHome) { }
    public override IEnumerator Display()
    {
        InitilizeSceneSetting();

        yield return GameController.Instance.PlayDynamicDialog(
            "A0",
            new DynamicDialogLine("OS", "今天理所當然的也是下雨天"),
            new DynamicDialogLine("OS", "附近都開始淹水了......")
        );

        //yield return GameController.Instance.PlayScenario("家裡 / ４／２８");//序章開始
        //MissionManager.Instance.NewMission("序章", MissionType.Main);
        //MissionManager.Instance.AddMissionLog("序章", "畢旅只剩一個月了...");
    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { new Day_1_ArriveSchool() };
    }
    private void InitilizeSceneSetting()
    {

        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
        //iObj_Manager.Obj_home_Bed.AddEvent(new BedInfo());

        //iObj_Manager.Obj_home_Desk.AddEvent(new DeskInfo());

        //iObj_Manager.Obj_home_Table.AddEvent(new TableInfo());

        //iObj_Manager.Obj_home_Tv.AddEvent(new TvInfo());

        //iObj_Manager.Obj_home_Sofa.AddEvent(new SofaInfo());

        //iObj_Manager.Obj_home_Hina.AddEvent(new HinaEmptyInfo());
            
        //iObj_Manager.Obj_home_Door.AddEvent(new DoorInfo());
        //iObj_Manager.Obj_home_Door.AddEvent(new GoToSchool());

        //========================================================

        iObj_Manager.Obj_School_Kaoru.AddEvent(new KaoruInfo());

        iObj_Manager.Obj_School_PencilCase.AddEvent(new School_HaveClass());

        iObj_Manager.Obj_School_Bento.AddEvent(new LunchSelf());
    }
}
public class Day_1_ArriveSchool : Story
{
    public Day_1_ArriveSchool() : base("抵達學校", EventKey.ArriveSchool) { }
    public override IEnumerator Display()
    {
        yield return GameController.Instance.PlayScenario("校園 / ４／２８");
        //yield return GameController.Instance.PassToTime(12, false);
    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { new Day_1_HaveClass() };
    }
}
public class Day_1_HaveClass : Story
{
    public Day_1_HaveClass() : base("上課", EventKey.HaveClass, true) { }
    public override IEnumerator Display()
    {
        yield return GameController.Instance.PlayDynamicDialog(
            "上完課",
            new DynamicDialogLine("OS", "下課後今天還是早點回家休息吧！")
        );
        
        MissionManager.Instance.SetMissionHint("回家");
        afterClass();
        yield break;
    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { new Day_1_MeetHina() };
    }
    private void afterClass()
    {
        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;

        iObj_Manager.Obj_home_Bed.AddEvent(new Sleep());
        iObj_Manager.Obj_home_Bed.AddEvent(new Rest());
        //iObj_Manager.Obj_home_Door.AddEvent(new GoOutDoor_Home()); 
        //iObj_Manager.Obj_home_Door.AddEvent(new GoToWorkPlace());

        //========================================================

        //iObj_Manager.Obj_School_Door.AddEvent(new GoShopping_School());
        //iObj_Manager.Obj_School_Door.AddEvent(new GoHome());
    }
}
public class Day_1_AfterClass : Story
{
    public Day_1_AfterClass() : base("上課", EventKey.StaySchool, true) { }
    public override IEnumerator Display()
    {
        yield return GameController.Instance.PlayDynamicDialog(
                    "上完課",
                    new DynamicDialogLine("OS", "總算是下課了，今天還是早點回家休息吧！")
                );

        MissionManager.Instance.SetMissionHint("回家");
        yield break;
    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { new Day_1_MeetHina() };
    }
}

public class Day_1_MeetHina : Story
{
    public Day_1_MeetHina() : base("遇見霏那", EventKey.ArriveHome) { }
    public override IEnumerator Display()
    {
        setUpAction();

        yield return GameController.Instance.PassToTime(DayTime.Night, false, "到了晚上...");
        yield return GameController.Instance.PlayScenario("便利商店 / ４／３０夜晚");
        MissionManager.Instance.AddMissionLog("序章", "撿到了一個大晴天娃娃...");

        yield return GameController.Instance.PlayDynamicDialog(
            "含水值",
            new DynamicDialogLine("OS", "霏那可以改變天氣的含水值？"),
            new DynamicDialogLine("OS", "難道天氣真的可以好轉了嗎...？")
            );
    }

    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() {};
    }
    private void setUpAction()
    {
        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;

        //iObj_Manager.Obj_home_Hina.RemoveEvent<HinaEmptyInfo>();

        iObj_Manager.Obj_home_Hina.AddEvent(new HinaInfo());
        iObj_Manager.Obj_home_Hina.AddEvent(new WakeHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new ChatWihHina());
        //iObj_Manager.Obj_home_Hina.AddEvent(new BreakfastWithHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new HinaPray());
        iObj_Manager.Obj_home_Hina.AddEvent(new Hina_MinightChack());

        iObj_Manager.Obj_home_Desk.AddEvent(new AbilityPractise());

        //========================================================

        iObj_Manager.Obj_School_PencilCase.AddEvent(new SchoolNap());

        //iObj_Manager.Obj_School_Door.AddEvent(new GoOutDoor_School());

        CharacterManager.Instance.MoveCharactor(CharactorName.Hina, LocationType.Home);
        Hina.Instance.ChangeState(HinaHomeState.sit);
    }
}
