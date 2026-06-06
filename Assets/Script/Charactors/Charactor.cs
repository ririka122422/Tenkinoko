using UnityEngine;

public abstract class Charactor : MonoBehaviour
{
    public abstract string _charactorDiscription { get; }

    public CharactorName CharactorNameEnum;

    // ¦aÂIª¬ºA¾÷
    public LocationType CurrentLocation = LocationType.Home;
    public LocationType NextLocation = LocationType.Home;
    public LocationType PreviousLocation = LocationType.Home;

    public Check Check = new Check();

    public abstract void Initilize(GameSaveData gameSaveData);
    public LocationType ParseLocationType(string locationType)
    {
        return LocationManager.Instance.ParseLocationType(locationType);
    }
    /*
    public virtual string ReceiveItem(ItemData item)
    {
        return "...";
    }*/
    public void MoveCharactor(LocationType locationType)
    {
        PreviousLocation = CurrentLocation;
        CurrentLocation = locationType;
        NextLocation = LocationType.None;
    }

    public virtual void UpdateCharactorOnNewDay()
    {
        
    }
}