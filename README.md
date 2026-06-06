# 平凡大學生與真陰晴不定女孩 (ShinTenkinoko)

一款以台灣為背景的 Unity 戀愛模擬 / 生活敘事遊戲。玩家需要與主角「霏那(Hina)」維持關係，她的情緒狀態會動態影響遊戲內的天氣。

---

## 開發環境需求

| 項目 | 版本 |
|------|------|
| Unity Editor | **6000.3.9f1** |
| Render Pipeline | Universal Render Pipeline (URP) 17.3.0 |

請透過 **Unity Hub** 開啟此專案，並確認已安裝對應版本的 Unity Editor。

---

## 第三方插件

### ⚠️ 付費插件（需自行購買，未包含於此 Repo）

以下插件因版權因素**未上傳至此 Repository**，clone 專案後需自行前往購買並手動安裝至 `Assets/` 目錄，否則專案將出現編譯錯誤。

| 插件名稱 | 來源 | 安裝路徑 | 用途 |
|----------|------|----------|------|
| **LeTai's Asset – Translucent Image** | [Unity Asset Store](https://assetstore.unity.com/packages/tools/gui/translucent-image-fast-ui-background-blur-78464) | `Assets/Le Tai's Asset/` | 模糊玻璃 UI 背景效果（用於選單、對話框等疊層） |

> 安裝後，以下腳本將恢復正常編譯：
> - `Assets/Script/CameraSetting.cs`
> - `Assets/Script/BlurSourceReconnecter.cs`

---

### 免費插件（已包含於 Repo）

以下插件已直接內含於專案中，clone 後可直接使用。

| 插件名稱 | 路徑 | 用途 |
|----------|------|------|
| **DOTween (Free)** | `Assets/Plugins/Demigiant/DOTween/` | 動畫 Tween 系統 |
| **TextMesh Pro** | `Assets/TextMesh Pro/` | 高品質文字渲染 |

---

### Unity Package Manager 套件（自動還原）

以下套件透過 `Packages/manifest.json` 管理，開啟專案時 Unity 會自動下載。

| 套件 | 版本 | 用途 |
|------|------|------|
| Universal Render Pipeline | 17.3.0 | 渲染管線 |
| Input System | 1.18.0 | 輸入管理 |
| AI Navigation | 2.0.10 | AI 導航 |
| Burst | 1.8.28 | 效能優化編譯 |
| Timeline | 1.8.10 | 動畫時間軸 |
| Visual Effect Graph | 17.3.0 | 視覺特效 |

---

## 字型說明

以下字型已包含於 `Assets/Font/` 中，請確認使用符合各字型的授權條款。

| 字型 | 授權 |
|------|------|
| jf open 粉圓 2.1 | [SIL Open Font License 1.1](https://github.com/justfont/open-huninn-font) |
| 源石黑體 2 TW / JP | [SIL Open Font License 1.1](https://github.com/ButTaiwan/genseki-font) |
| FakePearl Regular | 請確認字型授權 |

---

## 專案結構

```
Assets/
├── Audio/          # BGM、音效（.ogg）及對應 ScriptableObject
├── Font/           # TMP 字型資產
├── ImageFile/      # 立繪、CG、背景圖
├── Plugins/        # 第三方插件（DOTween）
├── Resources/      # DialogSO 等執行期動態載入資源
├── Scenes/         # 場景檔
│   ├── StartScene.unity      (index 0) 主選單
│   ├── GameScene.unity       (index 1) 核心遊玩
│   └── DemoScene_Dialog.unity (index 2)
├── Script/         # 全部 C# 腳本
├── Settings/       # URP Renderer / Pipeline 設定
├── UI_sprit/       # UI 圖片素材
└── Le Tai's Asset/ # ⚠️ 付費插件，需自行安裝（未包含）
```

---

## 開啟專案步驟

1. 確認已安裝 Unity **6000.3.9f1**
2. 至 Unity Asset Store 購買並下載 **LeTai's Asset – Translucent Image**
3. Clone 此 Repository
4. 在 Unity Hub 點選「Add project from disk」，選擇 clone 下來的資料夾
5. 將 Translucent Image 插件匯入至 `Assets/Le Tai's Asset/`
6. 開啟 `Assets/Scenes/StartScene.unity` 即可執行

---

## 授權

本專案的原創程式碼與美術資源版權歸作者所有，未經授權不得使用。  
各第三方插件與字型請遵守其各自的授權條款。
