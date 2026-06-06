using UnityEngine;
using System; // 需要引用 System

[CreateAssetMenu(fileName = "DialogSO", menuName = "Scriptable Objects/DialogSO")]
public class DialogSO : ScriptableObject
{
    public MainStoryGroup MainStory;

    [Space(20)]
    public LocationEventDialogGroup LocationEventDialog;
}

[Serializable]
public class MainStoryGroup
{
    [Header("共通線")]
    public TextAsset Prologue;
    public TextAsset Chapter1;
    public TextAsset Chapter2;
    public TextAsset Chapter3;
    public TextAsset Chapter4;
    public TextAsset Chapter5;
    public TextAsset Chapter6;
    public TextAsset Chapter7;
    public TextAsset Chapter8;
    public TextAsset Hina_BeforeBadEnd;
    public TextAsset Kaoru_BeforeBadEnd;

    [Header("霏那線")]
    public TextAsset Hina_Chapter1;
    public TextAsset Hina_Chapter2;
    public TextAsset Hina_Chapter3;
    public TextAsset Hina_Chapter4;
    public TextAsset Hina_Chapter5;
    public TextAsset Hina_Chapter6;
    public TextAsset Hina_TrueEnd;
    public TextAsset Hina_TrueEnd_After;
    public TextAsset Hina_BadEnd;
    public TextAsset Hina_HideEnd;

    [Header("薰線")]
    public TextAsset Kaoru_Chapter1;
    public TextAsset Kaoru_Chapter2;
    public TextAsset Kaoru_Chapter3;
    public TextAsset Kaoru_Chapter4;
    public TextAsset Kaoru_BadEnd;
    public TextAsset Kaoru_GoodEnd;
}

[Serializable]
public class LocationEventDialogGroup
{
    public TextAsset HinaEventDialogs;
    public TextAsset HomeEventDialogs;
    public TextAsset SchoolEventDialogs;
    public TextAsset WorkPlaceEventDialogs;
    public TextAsset ShoppingStreetEventDialogs;
    public TextAsset NightMarketEventDialogs;
}