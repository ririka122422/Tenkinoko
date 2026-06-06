using System.Collections.Generic;
using UnityEngine;

public class InteractableObjectManager : MonoBehaviour
{
    public static InteractableObjectManager Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("家裡")]
    public InteractableObject Obj_home_Bed = new Obj_Bed();
    public InteractableObject Obj_home_Desk = new Obj_Desk();
    public InteractableObject Obj_home_Table = new Obj_Table();
    public InteractableObject Obj_home_Tv = new Obj_Tv();
    public InteractableObject Obj_home_Sofa = new Obj_Sofa();
    public InteractableObject Obj_home_Hina = new Obj_Hina();
    public InteractableObject Obj_home_Door = new Obj_Door();
    [Header("學校")]
    public InteractableObject Obj_School_Door = new Obj_ClassDoor();
    public InteractableObject Obj_School_Kaoru = new Obj_Kaoru();
    public InteractableObject Obj_School_Bento = new Obj_Bento();
    public InteractableObject Obj_School_PencilCase = new Obj_PencilCase();

    // [關鍵] 用一個字典來管理所有物件，方便用 ID 查找
    private Dictionary<string, InteractableObject> _allObjects = new Dictionary<string, InteractableObject>();

    public void Initilize(GameSaveData gameSaveData)
    {
        RegisterAllObjects();
        RestoreFromSaveData(gameSaveData.InteractableObjects);
    }
    private void RegisterAllObjects()
    {
        _allObjects.Clear();

        AddToDict(Obj_home_Bed);
        AddToDict(Obj_home_Desk);
        AddToDict(Obj_home_Table);
        AddToDict(Obj_home_Tv);
        AddToDict(Obj_home_Sofa);
        AddToDict(Obj_home_Hina);
        AddToDict(Obj_home_Door);

        AddToDict(Obj_School_Door);
        AddToDict(Obj_School_Kaoru);
        AddToDict(Obj_School_Bento);
        AddToDict(Obj_School_PencilCase);
    }

    private void AddToDict(InteractableObject obj)
    {
        if (!_allObjects.ContainsKey(obj.ID))
        {
            _allObjects.Add(obj.ID, obj);
        }
        else
        {
            Debug.LogError($"重複的物件 ID: {obj.ID}，請檢查程式碼！");
        }
    }

    // --- 給存檔系統呼叫的方法 ---

    // 1. 收集所有物件的當前狀態
    public List<InteractableObjectSaveData> GetAllSaveData()
    {
        List<InteractableObjectSaveData> saveDataList = new List<InteractableObjectSaveData>();

        foreach (var kvp in _allObjects)
        {
            InteractableObject obj = kvp.Value;
            InteractableObjectSaveData data = new InteractableObjectSaveData();

            data.ObjectID = obj.ID;
            data.EventClassNames = obj.GetEventClassNames(); // 轉成字串列表

            saveDataList.Add(data);
        }
        return saveDataList;
    }

    // 2. 讀檔並還原
    public void RestoreFromSaveData(List<InteractableObjectSaveData> saveDataList)
    {
        if (saveDataList == null) return;

        foreach (var data in saveDataList)
        {
            // 透過 ID 找到對應的物件
            if (_allObjects.ContainsKey(data.ObjectID))
            {
                InteractableObject obj = _allObjects[data.ObjectID];
                // 還原它的選項
                obj.LoadEventsFromNames(data.EventClassNames);
            }
        }
        //Debug.Log("互動物件狀態已還原");
    }
}