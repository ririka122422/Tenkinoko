using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class ScriptPreprocessor : Editor
{
    [MenuItem("Assets/Visual Novel/預處理劇本", false, 10)]
    private static void PreprocessScript()
    {
        // 取得目前選取的物件
        Object selectedObject = Selection.activeObject;

        if (selectedObject == null)
        {
            Debug.LogError("請先選取一個 .txt 檔案！");
            return;
        }

        string path = AssetDatabase.GetAssetPath(selectedObject);

        // 檢查是否為 txt 檔案
        if (!path.EndsWith(".txt"))
        {
            Debug.LogError("此功能僅支援 .txt 文字檔！");
            return;
        }

        // 讀取檔案內容
        string[] lines = File.ReadAllLines(path);
        StringBuilder newContent = new StringBuilder();

        foreach (string line in lines)
        {
            string trimLine = line.Trim();

            // 1. 處理空行：直接保留
            // 如果原本劇本已經有空行，這裡會保留；如果不需要保留原空行可以註解掉這段
            if (string.IsNullOrWhiteSpace(trimLine))
            {
                newContent.AppendLine(line);
                continue;
            }

            // 2. 處理系統指令/註解/特殊標籤
            // 如果開頭是 [ (如 [MOVE]), { (如 {地點}), * (如 *動作), / (如註解)
            // 這些行保持原樣，不包裝進 DIALOG
            if (IsSystemLine(trimLine))
            {
                newContent.AppendLine(line);
                // 系統指令後也空一行嗎？如果想要更寬鬆可以加：
                // newContent.AppendLine(); 
                continue;
            }

            // 3. 處理對話與旁白
            string name = "OS";
            string content = trimLine;

            // 尋找冒號 (支援全形與半形)
            int colonIndex = -1;
            int fullColonIndex = trimLine.IndexOf('：');
            int halfColonIndex = trimLine.IndexOf(':');

            // 找出最早出現的冒號
            if (fullColonIndex != -1 && halfColonIndex != -1)
                colonIndex = Mathf.Min(fullColonIndex, halfColonIndex);
            else if (fullColonIndex != -1)
                colonIndex = fullColonIndex;
            else if (halfColonIndex != -1)
                colonIndex = halfColonIndex;

            // 如果有冒號，且冒號不在字串的最開頭或最結尾
            if (colonIndex > 0 && colonIndex < trimLine.Length - 1)
            {
                name = trimLine.Substring(0, colonIndex).Trim();
                content = trimLine.Substring(colonIndex + 1).Trim(); // 保留括號與內容
            }

            // 4. 寫入格式 (不移除括號，並在最後多加一行空白)
            // [DIALOG]
            // Name/
            // Content
            // (Empty Line)
            newContent.AppendLine("[DIALOG]");
            newContent.AppendLine($"{name}/");
            newContent.AppendLine(content);
            newContent.AppendLine(); // <--- 這裡加了空行！
        }

        // 產生新檔案路徑
        string directory = Path.GetDirectoryName(path);
        string fileName = Path.GetFileNameWithoutExtension(path);
        string newPath = Path.Combine(directory, $"{fileName}_預處理.txt");

        // 寫入檔案
        File.WriteAllText(newPath, newContent.ToString());

        // 重新整理 AssetDatabase 讓檔案立刻出現
        AssetDatabase.Refresh();

        Debug.Log($"劇本處理完成！已輸出至：{newPath}");

        // 自動選取新檔案
        Object newAsset = AssetDatabase.LoadAssetAtPath<Object>(newPath);
        Selection.activeObject = newAsset;
    }

    // 判斷是否為系統行或註解
    private static bool IsSystemLine(string line)
    {
        // 已經格式化過的行 (避免重複處理)
        if (line.StartsWith("[DIALOG]")) return true;
        if (line.EndsWith("/") && !line.Contains(" ")) return true; // 簡單判斷 Name/ 的情況

        // 原本的系統標籤
        if (line.StartsWith("[")) return true; // [MOVE], [source]
        if (line.StartsWith("{")) return true; // {地點}
        if (line.StartsWith("＊")) return true; // 註解
        if (line.StartsWith("*") && !line.Contains("/")) return true; // 註解 (如果不是 *男主*/ 這種已經處理好的)
        if (line.StartsWith("//")) return true; // 程式註解

        return false;
    }
}