# Unity 對話系統腳本編寫指南

> **版本：** v3.0  
> **最後更新：** 2026年

本文檔說明如何為 Unity 對話系統編寫腳本檔案。請編劇務必遵守以下格式規則。

---

## 目錄

1. [基礎規則](#1-基礎規則)
2. [章節標題](#2-章節標題)
3. [演出指令區塊 MOVE](#3-演出指令區塊-move)
4. [對話區塊 DIALOG](#4-對話區塊-dialog)
5. [完整範例](#5-完整範例)
6. [指令速查表](#6-指令速查表)

---

## 1. 基礎規則

### 1.1 註解

使用 **三個井號 `###`** 進行註解。程式會忽略 `###` 及其後方的所有文字。

```
Hina / Show          ### 這是註解，不會被執行
### 這整行都是註解
```

### 1.2 變數替換

在對話內容或角色名稱中使用以下關鍵字,會自動替換為玩家設定的名字：

- `*PlayerName*`
- `*男主*`

**範例：**
```
[DIALOG]
Hina/
早安，*男主*！
```
遊戲中會顯示為：「早安，[玩家設定的名字]！」

---

## 2. 章節標題

使用大括號 `{}` 包裹章節名稱。章節標題可包含額外資訊（如地點、日期）。

**格式：**
```
{章節名稱}
{地點 / 日期}
```

**範例：**
```
{序章：雨中的相遇}

{家裡 / ４／２９}

{校園 / ４／２９}
```

---

## 3. 演出指令區塊 [MOVE]

在 `[MOVE]` 區塊下編寫演出指令，**每行一個指令**。

### 3.1 全域系統指令

#### 切換背景音樂
```
SwitchBgm / BGM名稱 / 淡入秒數
```
**範例：**
```
SwitchBgm / 晴天室內 / 1.0
SwitchBgm / 雨天戶外 / 2.0
```

#### 延遲等待
```
Delay / 秒數
```
**範例：**
```
Delay / 0.5
Delay / 2
```

#### 控制對話框底圖
```
DialogTextPad / Show     ### 顯示對話框
DialogTextPad / Hide     ### 隱藏對話框
```

---

### 3.2 標題顯示系統

標題系統有兩種類型，各有不同的動畫效果。

**格式：**
```
Title / 類型 / 動畫名稱 / 標題文字
```

#### 類型 1：全螢幕大標題 (FullScreenTitle)

用於章節開頭的大標題演出。

```
Title / FullScreenTitle / FadeIn / 序章：拜託讓我告白吧！
Delay / 2
Title / FullScreenTitle / FadeOut / 序章：拜託讓我告白吧！
```

#### 類型 2：角落小標題 (BaseTitle)

用於場景標示，顯示在畫面角落。

```
Title / BaseTitle / SlideIn / 自己的房間
Title / BaseTitle / FadeOut / 自己的房間
```

**可用動畫：**
- `FadeIn` - 淡入
- `FadeOut` - 淡出
- `SlideIn` - 滑入（僅 BaseTitle）

---

### 3.3 角色與圖片指令

**格式：**
```
角色代號 / 指令 / 參數...
```

#### 常用角色代號

- `Hina` - 霏那
- `Kaoru` - 小薰
- `BGI` - 背景圖片

---

#### 指令說明

##### 1. 顯示/隱藏
```
Hina / Show      ### 顯示角色
Hina / Hide      ### 隱藏角色
```

##### 2. 角色退後
```
Hina / BackUp    ### 角色變暗，表示非當前說話者
```

##### 3. 設定位置
```
Hina / SetPos / 位置編號
Hina / SetPos / 位置編號 / 圖層順序
```

**位置編號：** 1-9（5 為中間）

**範例：**
```
Hina / SetPos / 5        ### 設定在中間位置
Kaoru / SetPos / 3 / 2   ### 設定在左側，圖層為2
```

##### 4. 切換圖片/表情
```
角色 / SetImg / 圖片名稱
```

**範例：**
```
Hina / SetImg / Hina_Happy
Kaoru / SetImg / Kaoru_Angry
BGI / SetImg / BGI_Class_Rain
```

> **注意：** 圖片名稱需對照素材清單

##### 5. 設定縮放
```
角色 / SetScale / 倍率
角色 / SetScale / Def    ### 恢復預設
```

**範例：**
```
Hina / SetScale / 1.2
Hina / SetScale / Def
```

##### 6. 播放動畫 ⭐ 新語法
```
角色 / SetAnime / 動畫名稱
```

**可用動畫：**
- `Jump1` - 跳一下
- `Jump2` - 跳兩下
- `HorizontalSway` - 水平震動
- `FadeIn` - 淡入
- `FadeOut` - 淡出

**範例：**
```
Hina / SetAnime / Jump1
Kaoru / SetAnime / HorizontalSway
BGI / SetAnime / FadeIn
```

> **重要：** 舊語法使用 `PlayAnime`，新語法統一使用 `SetAnime`

---

## 4. 對話區塊 [DIALOG]

**格式：**
```
[DIALOG]
角色名稱/
對話內容第一行
對話內容第二行
...
```

### 注意事項

1. **角色名稱後面一定要加斜線 `/`**
2. 對話內容可換行，遊戲中會自動接續
3. 遇到下一個 `[MOVE]` 或 `{章節標題}` 時，對話自動結束

### 特殊角色名

- `OS/` - 旁白/內心獨白（不顯示名字框）
- `*男主*/` - 顯示玩家設定的名字
- `？？？/` - 顯示為問號（用於未知角色）

**範例：**
```
[DIALOG]
Hina/
早安啊！*男主*！

[DIALOG]
*男主*/
……早安。

[DIALOG]
OS/
窗外的雨還在下著。

[DIALOG]
？？？/
你是誰？
```

---

## 5. 完整範例

以下是一個完整的場景示範：

```
{家裡 / ４／２９}

[MOVE]
SwitchBgm / 雨天室內 / 1.0
BGI / SetImg / BGI_Home_Rain
BGI / Show
Delay / 0.5
Title / FullScreenTitle / FadeIn / 序章：拜託讓我告白吧！
Delay / 2
Title / FullScreenTitle / FadeOut / 序章：拜託讓我告白吧！
Delay / 2
Title / BaseTitle / SlideIn / 家裡
DialogTextPad / Show

[DIALOG]
OS/
窗外的雨聲滴答作響，我望著天花板出神。

[DIALOG]
*男主*/
這雨到底要下到什麼時候……

[MOVE]
### 霏那登場
Hina / SetPos / 5
Hina / SetImg / Hina_Normal
Hina / Show
Delay / 0.5
Hina / SetImg / Hina_Happy
Hina / SetAnime / Jump1

[DIALOG]
霏那/
早安啊！*男主*！

[DIALOG]
*男主*/
……你是誰？

[MOVE]
Hina / SetImg / Hina_Doubtful

[DIALOG]
霏那/
欸？你不認識我嗎？

[MOVE]
### 場景切換
Title / BaseTitle / FadeOut / 家裡
BGI / SetAnime / FadeOut
Delay / 1
BGI / SetImg / BGI_Class
BGI / SetAnime / FadeIn
Title / BaseTitle / SlideIn / 教室
Delay / 0.5

[DIALOG]
OS/
來到學校後……

[MOVE]
Hina / Hide
Kaoru / SetPos / 5
Kaoru / SetImg / Kaoru_Normal
Kaoru / Show

[DIALOG]
薰/
早安，*男主*。

[MOVE]
DialogTextPad / Hide
```

---

## 6. 指令速查表

### 全域指令
```
SwitchBgm / [音樂名] / [秒數]
Delay / [秒數]
DialogTextPad / [Show/Hide]
Title / FullScreenTitle / [FadeIn/FadeOut] / [文字]
Title / BaseTitle / [SlideIn/FadeOut] / [文字]
```

### 角色指令（Hina / Kaoru / BGI）
```
[角色] / Show
[角色] / Hide
[角色] / BackUp
[角色] / SetPos / [1-9]
[角色] / SetPos / [1-9] / [圖層]
[角色] / SetImg / [圖片名稱]
[角色] / SetScale / [數字/Def]
[角色] / SetAnime / [動畫名稱]
```

### 對話區塊
```
[DIALOG]
[角色名稱]/
[對話內容]
```

---

## 常見問題

### Q: 動畫什麼時候播放？
A: 當執行到 `SetAnime` 指令時立即播放，通常會在動畫播完後加上 `Delay` 指令等待。

### Q: 如何讓角色說話時其他角色變暗？
A: 使用 `BackUp` 指令。例如：
```
[MOVE]
Hina / BackUp        ### 霏那變暗
Kaoru / SetImg / Kaoru_Happy    ### 小薰說話

[DIALOG]
薰/
我的台詞
```

### Q: 背景圖片需要先 Show 嗎？
A: 是的。BGI 也是角色的一種，需要先 `Show` 才會顯示。

### Q: 可以同時顯示多個角色嗎？
A: 可以。使用不同的 `SetPos` 位置即可。

---

## 編劇注意事項

1. **測試建議**：每寫完一個章節就測試一次，確保格式正確
2. **註解習慣**：善用 `###` 註解標記場景段落，方便後續修改
3. **動畫時機**：重要情緒轉折時使用動畫加強效果
4. **音樂搭配**：注意場景轉換時的背景音樂切換
5. **延遲控制**：適當使用 `Delay` 控制演出節奏

---

**祝編劇工作順利！** 🎬
