using System.Collections.Generic;

/// <summary>
/// 專門負責將文字檔解析為劇本物件的工具類別
/// </summary>
public static class DialogParser
{
    /// <summary>
    /// 解析劇本文字，回傳 "標題 -> 劇本內容" 的字典
    /// </summary>
    public static Dictionary<string, DialogScript> Parse(string scriptText)
    {
        Dictionary<string, DialogScript> scripts = new Dictionary<string, DialogScript>();
        string[] lines = scriptText.Split('\n');
        DialogScript currentDialogScript = null;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = GetCleanLine(lines[i]);

            // 過濾空行或註解
            if (string.IsNullOrEmpty(line) || line.StartsWith("//")) continue;

            // 1. 解析標題 {Title}
            if (line.StartsWith("{") && line.EndsWith("}"))
            {
                string title = line.Substring(1, line.Length - 2);
                currentDialogScript = new DialogScript(title);
                // 檢查是否重複，若重複則覆蓋或報錯，這裡選擇覆蓋
                if (scripts.ContainsKey(title)) scripts[title] = currentDialogScript;
                else scripts.Add(title, currentDialogScript);
                continue;
            }

            if (currentDialogScript == null) continue;

            // 2. 解析 [MOVE] 區塊
            if (line == "[MOVE]")
            {
                List<string> moveCommands = new List<string>();
                i++;
                while (i < lines.Length)
                {
                    string moveLine = GetCleanLine(lines[i]);

                    // 檢查是否是區塊結束 (遇到空行或是新的標籤)
                    if (string.IsNullOrEmpty(moveLine) || moveLine.StartsWith("[") || moveLine.StartsWith("{"))
                    {
                        // 如果是因為 ### 變成空字串，且原始行不為空，通常視為該行無效但不跳出
                        // 但為了邏輯一致性，這裡維持：若處理後為空行或遇到新標籤，則結束 MOVE
                        if (moveLine.StartsWith("[") || moveLine.StartsWith("{"))
                        {
                            i--; // 退回一行讓外層迴圈處理
                            break;
                        }
                        // 純空行，結束 MOVE
                        break;
                    }

                    moveCommands.Add(moveLine);
                    i++;
                }

                if (moveCommands.Count > 0)
                {
                    currentDialogScript.AddMove(moveCommands);
                }
                continue;
            }

            // 3. 解析 [DIALOG] 區塊
            if (line == "[DIALOG]")
            {
                i++;
                if (i >= lines.Length) continue;

                // 讀取名字
                string nameLine = GetCleanLine(lines[i]);
                string speakerName = nameLine.TrimEnd('/').Trim();
                if (speakerName == "OS") { speakerName = " "; }

                i++;
                string dialogContent = "";
                while (i < lines.Length)
                {
                    string contentLine = GetCleanLine(lines[i]);

                    // 遇到下一個標籤，停止讀取內容
                    if (contentLine.StartsWith("[") || contentLine.StartsWith("{"))
                    {
                        i--;
                        break;
                    }

                    if (string.IsNullOrEmpty(contentLine))
                    {
                        i++; // 空行就跳過，繼續讀下一行文字
                        continue;
                    }

                    dialogContent += contentLine;
                    i++;
                }

                currentDialogScript.AddDialog(speakerName, dialogContent);
                continue;
            }
        }

        return scripts;
    }

    /// <summary>
    /// 移除 ### 註解並去除前後空白
    /// </summary>
    private static string GetCleanLine(string rawLine)
    {
        if (string.IsNullOrEmpty(rawLine)) return "";
        int commentIndex = rawLine.IndexOf("###");
        if (commentIndex != -1)
        {
            rawLine = rawLine.Substring(0, commentIndex);
        }
        return rawLine.Trim();
    }
}