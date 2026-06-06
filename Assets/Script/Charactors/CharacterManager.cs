using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance;

    public event UnityAction OnCharactorMove;

    [Header("場景中的角色引用")]
    // 你可以在 Inspector 中把對應的 GameObject 拉進來
    // 或是讓程式自動去抓 Instance
    [SerializeField] private Hina hina;
    [SerializeField] private Kaoru kaoru;
    [SerializeField] private Player player;

    // 建立一個字典，方便用 Enum 快速查找到對應的角色實例
    private Dictionary<CharactorName, Charactor> characterMap;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // 初始化字典
        characterMap = new Dictionary<CharactorName, Charactor>();
    }

    private void Start()
    {
        // 確保引用存在 (如果 Inspector 沒拉，就嘗試用單例抓)
        if (hina == null) hina = Hina.Instance;
        if (kaoru == null) kaoru = Kaoru.Instance;
        if (player == null) player = Player.Instance;

        // 註冊到字典中
        RegisterCharacter(CharactorName.Hina, hina);
        RegisterCharacter(CharactorName.Kaoru, kaoru);
        RegisterCharacter(CharactorName.Player, player); 

        GameController.Instance.OnDisplay_DateChange += UpdateCharactorOnNewDay;
    }

    private void RegisterCharacter(CharactorName name, Charactor character)
    {
        if (character != null)
        {
            if (!characterMap.ContainsKey(name))
            {
                characterMap.Add(name, character);
            }
        }
        else
        {
            Debug.LogWarning($"[CharacterManager] 嘗試註冊 {name} 但實例為 null");
        }
    }

    /// <summary>
    /// 根據 Enum 取得角色物件 (這是給 ScheduledEvent 用的核心方法)
    /// </summary>
    public Charactor GetCharacter(CharactorName name)
    {
        if (characterMap.ContainsKey(name))
        {
            return characterMap[name];
        }

        Debug.LogWarning($"[CharacterManager] 找不到角色: {name}");
        return null;
    }

    /// <summary>
    /// 統一初始化所有角色 (可以在 GameLoop 開始時呼叫)
    /// </summary>
    public void InitializeAllCharacters(GameSaveData data)
    {
        // 確保資料不為空 (防呆)
        if (data == null)
        {
            Debug.LogError("[CharacterManager] 收到空的存檔資料！無法初始化角色。");
            return;
        }

        if (player != null) player.Initilize(data);
        if (hina != null) hina.Initilize(data);
        if (kaoru != null) kaoru.Initilize(data);
    }

    public void MoveCharactor(CharactorName charactorName,LocationType locationType)
    {
        Charactor character = characterMap[charactorName];
        if (character != null)
        {
            character.MoveCharactor(locationType);
        }
        OnCharactorMove?.Invoke();
    }

    public void UpdateCharactorOnNewDay()
    {
        player.UpdateCharactorOnNewDay();
        hina.UpdateCharactorOnNewDay();
        kaoru.UpdateCharactorOnNewDay();
    }

}


public enum CharactorName
{
    None,
    Hina,
    Kaoru,
    Player
}