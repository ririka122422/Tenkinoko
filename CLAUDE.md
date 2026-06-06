# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**ShinTenkinoko** ("平凡大學生與真陰晴不定女孩") is a Unity 6 narrative dating/life simulation game. Players manage a relationship with the main character Hina, whose emotional state dynamically influences in-game weather. The game spans April 29 – July 5 (in-game), targeting a Chinese-speaking audience.

- **Unity Version:** 6000.3.9f1
- **Render Pipeline:** Universal Render Pipeline (URP 17.3.0)
- **Key Libraries:** DOTween, TextMesh Pro, Unity Input System, AI Navigation, Burst, LeTai TranslucentImage (blur effects)

## Build & Development

This is a Unity project — there are no CLI build commands. Open via Unity Hub with Unity 6000.3.9f1.

**Scenes in build order:**
- `Assets/Scenes/StartScene.unity` (index 0) — main menu entry point
- `Assets/Scenes/GameScene.unity` (index 1) — core gameplay
- `Assets/Scenes/DemoScene_Dialog.unity` (index 2)

**Test framework:** Unity Test Framework package is included. Run tests via Unity Editor → Window → General → Test Runner.

## Architecture

### Scene & State Flow

`StartScene` → `GameScene` via `SceneTransitionManager`. Scene management uses a generic state machine:

```
StateController<TEnum>  (base class)
└── State<TEnum>        (individual state implementations)
└── SceneController     (extends StateController<SceneType>)
```

### GameScene Core Loop

```
TimeFlowSystem  (24-hour clock, DayTime enum: Morning/Noon/Afternoon/Evening/Night)
    ↓
GameController  (main orchestrator, chains coroutines for all sequenced logic)
    ├── LocationManager      (Home, Road, School, WorkPlace, ShoppingStreet, NightMarket)
    ├── Character System     (Hina, Kaoru, Player)
    ├── EventManager         (EventKey enum → Story execution)
    ├── DialogManager        (DialogSO scriptable objects → visual novel dialogue)
    ├── WeatherManager       (coupled to Hina's mood state via moisture system)
    ├── MissionManager       (quest/objective tracking)
    ├── EndingManager        (multiple ending branches)
    ├── InventoryManager     (ItemData SOs, InventorySlot list)
    ├── InteractableObjectManager  (registry of all scene interactables)
    └── GameTransistion      (location/day change animations)
```

### Character System

- Base class: `Charactor` (intentional project spelling — do not rename)
- **Hina** stats: Favorability, MoodStability (0–100), Pressure (0–100), SP/HinaSp (stamina 0–24), HinaAbilityValues (weather control 0–100), Satiety (0–10), H-Counter, ashamedHoursLeft (bad-end countdown)
- **Player** stats: CP (Charm Points 0–100), money, SP (0–MaxSP where MaxSP scales 5–24), BaseHourlyWage, FiredPenaltyDays
- 11 mood states (`HinaMood`): Normal, Happy, Excited, Shy, Sad, Angry, Anxious, Disgusted, Ashamed, Calm, Bored, Confident
- Hina home state tracked via enum: NotHome, InRoom, Sleeping, Eating, etc.
- Mood passively drives `WeatherManager` (≈80% base probability, modified by HinaAbilityValues)

### Event & Story System

- `EventManager` registers/executes `Story` abstract class instances triggered by `EventKey` enum values
- Stories support: conditional execution (`OtherCondition()`), chaining (`RegisterNextEvent`), failure paths (`DisplayFailed`)
- Dialogue content stored in `DialogSO` Scriptable Objects under `Assets/Resources/`
- `DialogManager` tracks played scripts to prevent replay; supports auto-mode, dialog log, and dynamic (code-driven) dialog

### Daily Event System

- `DailyEvent` base class with `DailyEventAnimationType` enum; displayed via `DailyEventPanel`
- Location-specific events: `Event_Bed`, `Event_Desk`, `Event_Door_Home`, `Event_Door_School`, `Event_Hina`, `Event_Kaoru`, `Event_PencilCase`, `Event_Sofa`, `Event_Table`, `Event_Tv`, `Event_WorkPlace`
- Each event can trigger stories and consume SP/time resources

### Location System

- `Location` base class with `OnEnterLocation`, `OnExitLocation`, `UpdateLocation` lifecycle hooks
- Implementations: `LE_Home`, `LE_School`, `LE_Road`, `LE_WorkPlace`, `LE_ShoppingStreet`, `LE_NightMarket`
- Special sub-locations: `Home_Hina`, `Home_HinaChangeWeather`, `Home_HinaInfoPanel`
- Map interactability is disabled during transitions and active events

### Interactable Object System

- `InteractableObjectManager` maintains a central registry; `InteractableObject` base class uses an ID system for save/load
- Implementations: `Obj_Bed`, `Obj_Desk`, `Obj_Table`, `Obj_Tv`, `Obj_Sofa`, `Obj_Hina`, `Obj_Door`, `Obj_ClassDoor`, `Obj_Kaoru`, `Obj_Bento`, `Obj_PencilCase`

### Mission & Ending Systems

- `MissionManager`: missions are typed/named; tracks chapter flags (`FinishCh0`, `FinishCh1`) and timestamped mission logs; current objective hints appear in HUD
- `EndingManager`: branches — `MeetKaoruTooFast` (Bad), `Bad_NoLove`, `Bad_TaipeiFlooded`, `Good_TaipeiRestored`, `True_FavorabilityMax`, `Bad_ThreeColorBeans`; ending state is locked after trigger

### Weather System

- `WeatherType`: Sunny, Rainy, Cloud, Typhoon, Null
- `WeatherManager` tracks moisture (0–2000); weather changes run on a time-based passive schedule
- Mood-to-weather coupling is probabilistic — do not make it deterministic

### Calendar & Time

- `WeakDaysManager`: game date range April 29 – July 5 (in-game year), `DayType` (Weekday/Weekend/SpecialDay), `Days` enum for day-of-week; tracks remaining days and school-trip countdown
- `CallenderPanelManager`: calendar UI with per-date weather icons, today/past/forecast/normal styling, and `ScheduledEvent` entries

### Save System

`GameSaveData` serializes full state: character attributes, time/calendar, inventory, active stories, location state, shop records, interactable object state, crossy road state. Saved as JSON to `persistentDataPath`. `SaveLoadManager` + `SaveLoad_UIManager` handle 10 save slots with preview screenshots.

### UI Layer

- `HomePageUIManagr`: main HUD — money, SP, CP, date, DayTime, weather, moisture slider; animated number displays for gains/losses via `UnityAction` subscriptions
- `PhoneController`: phone UI hub with notification queue (CanvasGroup fade); sub-panels for missions (`Phone_MissionUI`), achievements (`Phone_AchievementUI`)
- `MenuSelecter`: in-game pause menu (quick-save/load/settings) with hover animation
- `ActionChacker` / `ConfirmationPopup`: Yes/No confirmation dialogs with blur overlay
- `CameraSetting`: smooth blur transitions via LeTai TranslucentImage
- `ImageManager`: centralized sprite/CG loader using `DialogImageSO`
- `GalleryManager`: CG gallery with animator-based show/hide and blur integration
- `CharactorInfoPanel`: character stats display (Favorability, Mood, MoodStability for Hina; Favorability for Kaoru)
- `SettingPanelManager`: game options/settings UI

### Shop & Inventory

- `ShopManager` + `Store` data + `ShopThemePackSO` (visual theme per store); `StoreTrigger` provides location-based access
- Tracks global and per-visit purchase records; supports free-item slots (`freeFood`, `freeDoll`)
- `InventoryManager`: `InventorySlot` list backed by `ItemData` SOs; item add/remove fires `UnityAction` events
- `InventoryUI_Manager` + `InventorySlotPanel` render inventory UI

### Audio System

`AudioManager` singleton manages BGM, SFX, and environment audio via `AudioMixer`. Audio assets are organized in `BGM_SO` and `AudioPool_SO` Scriptable Objects. Use coroutine-based fade transitions between BGM tracks.

### Minigames

- `CrossyRoadGameController` / `HinaCrossyRoadGameController` — Frogger-style with procedural map generation (`CRH_MapGenerator`), object pooling (`CR_ObjectPoolManager`), traffic light system, result enum `CRH_GameResult`; full game state persisted in save data
- `CookingGameController`, `HinaPrayGameController`, `WakeHinaGame`, `BathHGame`, `SleepGame`, `Hina_HGame` — standalone minigame controllers

## Key Conventions

**Patterns in use:**
- Singleton: `public static [ClassName] Instance;` initialized in `Awake()`
- Heavy use of coroutines (`IEnumerator`) for sequenced game logic and animations — `GameController` chains coroutines for complex sequences (time passing → weather change → new day → story execution)
- Enum-driven state: `SceneType`, `LocationType`, `HinaMood`, `DayTime`, `EventKey`, `GameTransitionType`, `DayType`
- Inspector configuration via `[SerializeField]`, `[Header]`, `[Tooltip]`
- `UnityAction` / `UnityEvent` for reactive UI updates (weather changes, time changes, money/SP gains)

**Established misspellings to preserve (used project-wide):**
- `Charactor` (not `Character`)
- `Initilize` (not `Initialize`)
- `GameTransistion` (not `GameTransition`)
- `Callender` (not `Calendar`) — used in `CallenderPanelManager` and related files
- `WeakDays` (not `WeekDays`) — used in `WeakDaysManager`

**Asset organization:**
- Character CGs and backgrounds: `Assets/ImageFile/` (organized by character: Hina, Kaoru, DailyEvent)
- UI sprites: `Assets/UI_sprit/`, `Assets/UI_TamiBow/`
- Fonts: TextMesh Pro fonts in `Assets/Font/` (jf-openhuninn, JP, TW variants)
- Editor utilities: `Assets/Script/Editor/` (ScriptPreprocessor, LegacyTextToTMP, TMPFontSwapper)

**Input:** Uses Unity's new Input System. Input action asset at `Assets/InputActions.inputactions`. Central input processing via `SystemCommandProcesser`.
