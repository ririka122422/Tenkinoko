using System.Collections.Generic;
using System;
using UnityEngine;


// DialogScript, DialogLine, LineType 類別保持不變 (請保留在檔案下方)
[Serializable]
public class DialogScript
{
    public string title;
    public List<DialogLine> lines = new List<DialogLine>();
    public DialogScript(string title) { this.title = title; }
    public void AddMove(List<string> moveCommands)
    {
        lines.Add(new DialogLine { lineType = LineType.Move, moveCommands = moveCommands });
    }
    public void AddDialog(string speakerName, string content)
    {
        lines.Add(new DialogLine { lineType = LineType.Dialog, speakerName = speakerName, dialogContent = content });
    }
}
[Serializable]
public class DialogLine
{
    public LineType lineType;
    public string speakerName;
    public string dialogContent;
    public List<string> moveCommands;
}
public enum LineType { Dialog, Move }