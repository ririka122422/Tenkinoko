using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using System.Collections; // 引用 Linq 方便處理

public abstract class InteractableObject
{
    public string ID { get; private set; }
    public string Name;
    public List<DailyEvent> events = new List<DailyEvent>();
    public Check Check = new Check();
    public InteractableObject(string id, string name)
    {
        ID = id;
        Name = name;
    }

    public void AddEvent(DailyEvent evt)
    {
        if (evt == null) { return; }
        if (!events.Exists(x => x.GetType() == evt.GetType()))
        {
            events.Add(evt);
        }
        else
        {
            Debug.LogWarning($"已加入相同DailyEvent => {evt.EventName}");
        }
    }

    public void RemoveEvent<T>() where T : DailyEvent
    {
        DailyEvent target = events.Find(x => x is T);
        if (target != null) events.Remove(target);
    }
    public DailyEvent GetEvent<T>() where T : DailyEvent
    {
        DailyEvent target = events.Find(x => x is T);
        if (target != null) return target;
        else return null;
    }

    public virtual IEnumerator OnClickDisplay()
    {
        //  呼叫時的對話之類的
        yield break;
    }

    public void ClearEvents()
    {
        events.Clear();
    }

    public List<string> GetEventClassNames()
    {
        return events.Select(e => e.GetType().FullName).ToList();
    }

    public void LoadEventsFromNames(List<string> classNames)
    {
        events.Clear(); 
        foreach (string className in classNames)
        {
            Type t = Type.GetType(className);
            if (t != null)
            {
                DailyEvent newEvent = (DailyEvent)Activator.CreateInstance(t);
                events.Add(newEvent);
            }
            else
            {
                Debug.LogWarning($"[InteractableObject] 無法還原事件: {className}，找不到該類別。");
            }
        }
    }
}

//家裡
public class Obj_Bed : InteractableObject
{
    public Obj_Bed() : base("Home_Bed","床") { }
}
public class Obj_Desk : InteractableObject
{
    public Obj_Desk() : base("Home_Desk", "書桌") { }
}
public class Obj_Table : InteractableObject
{
    public Obj_Table() : base("Home_Table", "圓桌") { }
}
public class Obj_Tv : InteractableObject
{
    public Obj_Tv() : base("Home_Tv", "電視螢幕") { }
}
public class Obj_Sofa : InteractableObject
{
    public Obj_Sofa() : base("Home_Sofa", "懶骨頭沙發") { }
}
public class Obj_Hina : InteractableObject
{
    public Obj_Hina() : base("Home_Hina", "霏那") { }
    public override IEnumerator OnClickDisplay()
    {
        if (Check.isHinaSleeping()) { yield break; }
        yield return GameController.Instance.PlayDynamicDialog(
                $"呼叫霏那",
            new DynamicDialogLine("霏那", "怎麼啦~")
        );
    }
}
public class Obj_Door : InteractableObject
{
    public Obj_Door() : base("Home_Door", "門") { }
}

//教室

public class Obj_ClassDoor : InteractableObject
{
    public Obj_ClassDoor() : base("School_Door", "教室門") { }
}
public class Obj_Kaoru : InteractableObject
{
    public Obj_Kaoru() : base("School_Kaoru", "小薰") { }
}
public class Obj_Bento : InteractableObject
{
    public Obj_Bento() : base("School_Bento", "便當") { }
}
public class Obj_PencilCase : InteractableObject
{
    public Obj_PencilCase() : base("School_PencilCase", "筆袋") { }
}