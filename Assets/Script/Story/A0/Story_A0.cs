using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Story_D1_0 : Story
{
    public Story_D1_0() : base("序章", EventKey.ArriveHome) { }
    public override IEnumerator Display()
    {
        Setting();

        yield return GameController.Instance.PlayScenario("序章 改變1");

        WakeHinaGame.Instance.OpenGame(WakeHinaGameMode.AlwaysFail);
        yield return GameController.Instance.PlayDynamicDialog("遊玩提示",
            new DynamicDialogLine("OS", "搖一搖她的頭吧？")
        );
        yield return new WaitUntil(() => WakeHinaGame.Instance.IsGameFinished == true);

        yield return GameController.Instance.PlayScenario("序章 改變2");
        yield return GameController.Instance.PlayDynamicDialog("序章 改變3",
            new DynamicDialogLine("OS", "算了，先把早餐做了吧，要是為了叫醒她而耽誤了時間就麻煩了。")
        );

        yield return cookingGame();

        yield return GameController.Instance.PlayScenario("序章 改變4");
        Hina.Instance.WakeUpHina();

        yield return GameController.Instance.PassToTime(10,false);
    }
    private IEnumerator cookingGame()
    {
        bool isFinished = false;
        CookingGameController.Instance.StartCookingGame(
            StoryName,
            (result) => { isFinished = true; },
            CookingGameMode.ForceGood,
            false
        );

        yield return new WaitUntil(() => isFinished == true);
    }



    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { /*new Story_D1_1() */};
    }
    private void Setting()
    {
        InventoryManager.Instance.AddItem(ShopManager.Instance.freeFood, 4);
        InventoryManager.Instance.AddItem(ShopManager.Instance.freeDoll, 4);

        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
        iObj_Manager.Obj_home_Table.AddEvent(new MakeFood());
        iObj_Manager.Obj_home_Table.AddEvent(new GiveFoodToHina());

        CharacterManager.Instance.MoveCharactor(CharactorName.Hina, LocationType.Home);
        Hina.Instance.ChangeState(HinaHomeState.sleep);

        //LE_Home.Instance.ShowOutDoorButton(false); 
        //LE_Home.Instance.ShowCookingButton(false); 

        iObj_Manager.Obj_home_Door.AddEvent(new GoOutDoor_());

        iObj_Manager.Obj_home_Hina.AddEvent(new Bath());
        iObj_Manager.Obj_home_Hina.AddEvent(new WakeHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new ChatWihHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new HinaTraining());
        iObj_Manager.Obj_home_Hina.AddEvent(new Sleep());

        //iObj_Manager.Obj_home_Bed.AddEvent(new Rest());

        iObj_Manager.Obj_home_Desk.AddEvent(new AbilityPractise());

        iObj_Manager.Obj_School_Kaoru.AddEvent(new SchoolNap());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new School_HaveClass());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new SkipClass());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new HaveFood());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new LeaveSchool());

    }
}

/*
public class Story_D1_1 : Story
{
    public Story_D1_1() : base("序章", EventKey.MakeFood) { }
    public override IEnumerator Display()
    {
        bool isFinished = false;
        Setting();

        CookingGameController.Instance.StartCookingGame(
            (result) => { isFinished = true; },
            CookingGameMode.ForceGood,
            false
        );

        // 【修正這裡】改成 == true，或者是直接寫 isFinished
        yield return new WaitUntil(() => isFinished == true);
        // 也可以寫成：yield return new WaitUntil(() => isFinished);

        // 這樣劇情就會乖乖等小遊戲的 callback 觸發後才播放了
        yield return GameController.Instance.PlayScenario("序章 改變4");
        Hina.Instance.WakeUpHina();
    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { new Story_D1_2() };
    }
    private void Setting()
    {
        LE_Home.Instance.ShowOutDoorButton(true);
        LE_Home.Instance.ShowCookingButton(true); 

        InteractableObjectManager iObj_Manager = InteractableObjectManager.Instance;
        iObj_Manager.Obj_home_Door.AddEvent(new GoOutDoor_());

        iObj_Manager.Obj_home_Hina.AddEvent(new Bath());
        iObj_Manager.Obj_home_Hina.AddEvent(new WakeHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new ChatWihHina());
        iObj_Manager.Obj_home_Hina.AddEvent(new Hina_MinightChack());
        iObj_Manager.Obj_home_Hina.AddEvent(new HinaTraining());
        iObj_Manager.Obj_home_Hina.AddEvent(new Sleep());

        iObj_Manager.Obj_home_Bed.AddEvent(new Rest());

        iObj_Manager.Obj_home_Desk.AddEvent(new AbilityPractise());

        //iObj_Manager.Obj_School_Door.AddEvent(new GoHome());
        //iObj_Manager.Obj_School_Door.AddEvent(new GoOutDoor_());
        //iObj_Manager.Obj_School_Kaoru.AddEvent(new KaoruInfo());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new SchoolNap());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new School_HaveClass());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new SkipClass());
        iObj_Manager.Obj_School_Kaoru.AddEvent(new HaveFood()); 
        iObj_Manager.Obj_School_Kaoru.AddEvent(new LeaveSchool()); 

        /*
        iObj_Manager.Obj_School_Bento.AddEvent(new LunchSelf());
        iObj_Manager.Obj_School_Bento.AddEvent(new SchoolNap());
        

    }
}

public class Story_D1_2 : Story
{
    public Story_D1_2() : base("序章", EventKey.None) { }
    public override IEnumerator Display()
    {
        yield break;

    }
    public override List<Story> RegisterNextEvent()
    {
        return new List<Story>() { };
    }
    private void Setting()
    {

    }
}
*/