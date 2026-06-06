using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// === 地點事件父類別 ===
public abstract class Location : MonoBehaviour
{
    public GameObject LocationMap;
    public CanvasGroup ButtonsCanvasGroup;
    public Animator LocationAnimator;

    public ScheduledEvent OnEnerLocationScheduledEvent;

    public Check Check = new Check();
    public void Initilize()
    {
        initilize();
        SetMapInteractable(false);
        LocationMap.SetActive(false);
    }
    protected abstract void initilize();
    /*
    // [修改] 改成回傳 DialogInfo (包含 檔案 + Key)
    public virtual DialogInfo GetLocationEnterDialogInfo(DayTime time)
    {
        return new DialogInfo(null, null); // 預設回傳無效資訊
    }

    public virtual DialogInfo GetExitDialogInfo(DayTime time)
    {
        return new DialogInfo(null, null);
    }*/

    public virtual IEnumerator OnEnterLocation()
    {
        Debug.Log($"無指派進入事件");
        yield return null;
    }
    public virtual IEnumerator OnExitLocation()
    {
        Debug.Log($"無指派離開事件");
        yield return null;
    }

    //public abstract void UpdateLocationMap();//更新地圖上的變化
    public virtual IEnumerator StayLocation() { yield return null; }//顯示遊戲玩法或選項
    public virtual void UpdateLocation() { }
    public IEnumerator ShowLocationMap()
    {
        LocationMap.SetActive(true);
        UpdateLocation();
        SetMapInteractable(true);
        yield return null;
    }
    public IEnumerator CloseLocationMap()
    {
        SetMapInteractable(false);
        LocationMap.SetActive(false);
        yield return null;
    }
    public void SetMapInteractable(bool Interactable)
    {
        ButtonsCanvasGroup.interactable = Interactable;
    }
    public Sprite GetBgiSprit()
    {
        DayTime time = TimeFlowSystem.Instance.CurrentDayTime;
        WeatherType weatherType = WeatherManager.Instance.CurrentWeather;
        return GetBgiSprit(time, weatherType);
    }
    public abstract Sprite GetBgiSprit(DayTime time, WeatherType weather);
    public abstract string GetBgiName(DayTime time, WeatherType weather);

}


