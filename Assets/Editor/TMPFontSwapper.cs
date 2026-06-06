using UnityEngine;
using UnityEditor;
using TMPro;

public class TMPFontSwapper : EditorWindow
{
    private TMP_FontAsset oldFont;
    private TMP_FontAsset newFont;

    [MenuItem("Tools/TMP Font Swapper")]
    public static void ShowWindow()
    {
        GetWindow<TMPFontSwapper>("字體替換工具");
    }

    private void OnGUI()
    {
        GUILayout.Label("批量替換場景中的 TMP 字體", EditorStyles.boldLabel);
        GUILayout.Space(10);

        oldFont = (TMP_FontAsset)EditorGUILayout.ObjectField("舊字體 (要被換掉的)", oldFont, typeof(TMP_FontAsset), false);
        newFont = (TMP_FontAsset)EditorGUILayout.ObjectField("新字體 (要換上的)", newFont, typeof(TMP_FontAsset), false);

        GUILayout.Space(20);

        if (GUILayout.Button("開始替換 (Apply)"))
        {
            if (oldFont == null || newFont == null)
            {
                EditorUtility.DisplayDialog("錯誤", "請確認兩個字體欄位都已經填入！", "好");
                return;
            }

            SwapFonts();
        }
    }

    private void SwapFonts()
    {
        // --- 修改點開始 ---
        // 使用新的 API，設定為「包含隱藏物件」且「不排序(速度最快)」
        TMP_Text[] allTextObjects = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        // --- 修改點結束 ---

        int count = 0;

        Undo.IncrementCurrentGroup();
        string undoGroupName = "Swap TMP Fonts";
        Undo.SetCurrentGroupName(undoGroupName);

        foreach (TMP_Text textComponent in allTextObjects)
        {
            if (textComponent.font == oldFont)
            {
                Undo.RecordObject(textComponent, undoGroupName);

                textComponent.font = newFont;

                // 確保材質也更新，避免殘留舊的 Outline 設定
                textComponent.fontSharedMaterial = newFont.material;

                EditorUtility.SetDirty(textComponent);
                count++;
            }
        }

        Undo.CollapseUndoOperations(Undo.GetCurrentGroup());

        EditorUtility.DisplayDialog("完成", $"成功替換了 {count} 個文字物件！", "太棒了");
    }
}