using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Story
{
    public string StoryName;
    public EventKey TriggerEventKey;
    public bool ContinewDailyEvent;
    public Story(string storyName, EventKey triggerEventKey, bool continewDailyEvent = false)
    {
        StoryName = storyName;
        TriggerEventKey = triggerEventKey;
        ContinewDailyEvent = continewDailyEvent;
    }
    public virtual bool OtherCondition()
    {
        return true;
    }
    public virtual IEnumerator Display()
    {
        yield return null;
    }
    // 新增：當 OtherCondition 為 false 時要執行的劇情
    public virtual IEnumerator DisplayFailed()
    {
        yield return null;
    }
    public virtual List<Story> RegisterNextEvent()
    {
        Debug.LogWarning($"{StoryName}未綁定下個事件");
        //下一個要推上EventManager監測的Story
        return null;
    }
}