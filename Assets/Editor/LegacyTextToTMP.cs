using UnityEngine;
using UnityEditor;
using UnityEngine.UI; // 引用舊版 UI
using TMPro; // 引用 TextMeshPro

public class LegacyTextToTMP : EditorWindow
{
    private TMP_FontAsset newFontAsset;
    private bool keepColor = true; // 選項：是否保留原本的顏色
    private bool keepAlignment = true; // 選項：是否保留原本的對齊

    [MenuItem("Tools/Legacy Text to TMP Converter")]
    public static void ShowWindow()
    {
        GetWindow<LegacyTextToTMP>("Text 升級工具");
    }

    private void OnGUI()
    {
        GUILayout.Label("將舊版 Text 升級為 TextMeshPro", EditorStyles.boldLabel);
        GUILayout.Space(10);

        newFontAsset = (TMP_FontAsset)EditorGUILayout.ObjectField("要套用的 TMP 字型", newFontAsset, typeof(TMP_FontAsset), false);

        keepColor = EditorGUILayout.Toggle("保留文字顏色", keepColor);
        keepAlignment = EditorGUILayout.Toggle("保留對齊方式", keepAlignment);

        GUILayout.Space(20);

        if (GUILayout.Button("開始轉換 (Convert)"))
        {
            if (newFontAsset == null)
            {
                EditorUtility.DisplayDialog("錯誤", "請先指定一個 TMP Font Asset！", "好");
                return;
            }

            if (EditorUtility.DisplayDialog("警告", "這將會移除場景中所有的舊版 Text 組件並替換為 TMP。\n\n如果有腳本引用這些 Text，引用將會遺失(Missing)。\n確定要繼續嗎？", "衝啦", "先不要"))
            {
                Convert();
            }
        }
    }

    private void Convert()
    {
        // 1. 找到所有舊版 Text
        Text[] legacyTexts = FindObjectsByType<Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (legacyTexts.Length == 0)
        {
            EditorUtility.DisplayDialog("資訊", "場景中找不到任何舊版 Text 組件。", "好");
            return;
        }

        Undo.IncrementCurrentGroup();
        string undoGroup = "Convert Text to TMP";
        Undo.SetCurrentGroupName(undoGroup);

        int count = 0;

        foreach (Text oldText in legacyTexts)
        {
            GameObject go = oldText.gameObject;

            // 2. 暫存舊資料
            string content = oldText.text;
            float fontSize = oldText.fontSize; // 舊版是 int，但轉成 float 沒問題
            Color color = oldText.color;
            TextAnchor alignment = oldText.alignment;
            bool raycastTarget = oldText.raycastTarget;
            FontStyle fontStyle = oldText.fontStyle;
            bool richText = oldText.supportRichText;

            // 紀錄 Undo (這步很重要，不然刪掉就救不回來了)
            Undo.RecordObject(go, undoGroup);

            // 3. 銷毀舊組件 (必須用 DestroyImmediate 因為是在編輯模式)
            Undo.DestroyObjectImmediate(oldText);

            // 4. 新增 TMP 組件
            TextMeshProUGUI newTMP = Undo.AddComponent<TextMeshProUGUI>(go);

            // 5. 寫入資料
            newTMP.font = newFontAsset;
            newTMP.text = content;
            newTMP.fontSize = fontSize;
            newTMP.raycastTarget = raycastTarget;
            newTMP.richText = richText;

            if (keepColor) newTMP.color = color;

            if (keepAlignment) newTMP.alignment = MapAlignment(alignment);

            // 簡單的粗體/斜體對應
            if (fontStyle == FontStyle.Bold) newTMP.fontStyle = FontStyles.Bold;
            else if (fontStyle == FontStyle.Italic) newTMP.fontStyle = FontStyles.Italic;
            else if (fontStyle == FontStyle.BoldAndItalic) newTMP.fontStyle = FontStyles.Bold | FontStyles.Italic;

            // 確保材質正確
            newTMP.fontSharedMaterial = newFontAsset.material;

            EditorUtility.SetDirty(go);
            count++;
        }

        Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        EditorUtility.DisplayDialog("完成", $"成功升級了 {count} 個文字物件！\n(按 Ctrl+Z 可復原)", "太棒了");
    }

    // 輔助函式：將舊版對齊轉換為 TMP 對齊
    private TextAlignmentOptions MapAlignment(TextAnchor anchor)
    {
        switch (anchor)
        {
            case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
            case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
            case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
            case TextAnchor.MiddleLeft: return TextAlignmentOptions.Left;
            case TextAnchor.MiddleCenter: return TextAlignmentOptions.Center;
            case TextAnchor.MiddleRight: return TextAlignmentOptions.Right;
            case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
            case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
            case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
            default: return TextAlignmentOptions.TopLeft;
        }
    }
}