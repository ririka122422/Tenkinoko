using UnityEngine;
using System;

[Serializable]
public class DialogInfo
{
    public TextAsset ScriptFile = null; // 劇本檔案
    public string TitleKey = null;      // 劇本內的標題 Key

    // 檢查是否有效
    public bool IsValid => ScriptFile != null && !string.IsNullOrEmpty(TitleKey);

    // 建構子方便使用
    public DialogInfo(TextAsset textAsset, string key)
    {
        ScriptFile = textAsset;
        TitleKey = key;
    }
}