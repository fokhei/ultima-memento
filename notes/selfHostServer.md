# 自架 Ultima Memento Server 

## 1. 啟動與初始登入

- **啟動 Server**：`World.exe`
- **啟動 Client**：`TazUO-Launcher/TazUOLauncher.exe`
- **Client 初始設定**：先設定 Profile `"Testings"`，指定 `UO Directory` 位置（指向 `Data Files` 資料夾）。
- **Owner 預設帳號**：`admin` | `password`（內含角色 `Dungeon Master`）
- **查看 Admin 指令**：使用 `[helpadmin` 查看所有可用的 admin 指令。

---

## 2. 重設資料

- Server 的資料（帳號、世界狀態）儲存在 `World/Saves`，刪除該資料夾即可重設資料。
- 在沒有資料的情況下啟動 Server，系統會詢問第一個 Owner 帳號的名稱及密碼。
- **已知 Bug**：創建第一個角色後，角色會失去名字且無法儲存，此時使用 `[props` 指令重新修改名字即可修正。
- **重構世界**：進入遊戲後，使用 `[admin` 指令，依序點選：`ADMINISTER > World Building > Build World`。

---

## 3. 設定及修改功能

> 修改後只需重啟 Server 即可套用。



### 讓 `[addmenu` 指令顯示預覽圖
- 如果是自己的 fork，已套用此修改。
- 手動套用方式：將自行修改好的 `AddGump.cs` 放入 `World\Source\Scripts\System\Gumps`，取代舊的 `AddGump.cs`。

### Server Setting
檔案路徑：`World\Info\Scripts\Settings.cs`

| 設定項目 | 說明 | 預設值 |
| :--- | :--- | :--- |
| `S_DeleteDays` | 角色創建後多少天才可刪除 | `3.0` |
| `S_HousesPerAccount` | 每個帳號可擁有的房屋數量 | `2` |
| `S_HouseStoragePercent` | 房屋儲存增量 | `1.20` |
| `S_BondDays` | 寵物需要多少天才能結盟 | `7` |
| `S_GetTimeBetweenQuests` | 任務板重接時間（分鐘） | `60` |
| `S_GetTimeBetweenArtifactQuests` | 重複取得神兵時間（分鐘） | `20160` |
| `S_GetUnidentifiedChance` | 未鑑定物品機率 | `50` |

### 任務設定
檔案路徑：`World\Source\Scripts\Engines and Systems\Quests\Core\Definitions\TheWar.cs`
- `GetRestartDelay`：任務「The War」（取得製作武器配方的重要任務）的重接間距。

---

## 4. 玩家設定

### Character > OPTIONS
- **Video**
  - `Renderer` > `FPS Cap`
  - `Viewport` > `Fullsize viewport`
  - `Lighting` > `Alternative lights`
  - `Misc` > `Take a screenshot on death`
- **Interface**
  - `Containers` > `Original`：開啟 `Double click to loot items inside containers`
  - `Containers` > `Grid`：設定 `Grid Container Styling`
- **Assistant**
  - `Agents`：各種自動化設定（初期可先不用，熟悉遊戲後對常用／重複性動作很有用）。
  - `Macros`：可製作／匯入按鍵與熱鍵巨集（**超重要！**）。
tazUO 完全可以取代第三方輔助軟件, 直接支持 UO 桌面, 建議慢慢熟習 tazUO 所有功能。

#### 必做熱鍵／按鍵推介
- `all names`
- `tootgle circle trans`
- `tootgle tree strumps`
- `use last object`
- `last skill`
- `cast last spell`
- `[bandself`
- `useSkill: arms lore`
- `useSkill: mercantile`
- `useSkill: tasting`


### Character > HELP
- `Actions`：設定 Crafting / Harvesting / Loot Container。
- `Magic Toolbars`：非 UO 傳統法術／技能（如 Bard Songs、Elemental Spell 等）無法簡單建立快捷圖示，可在此設定專用快捷圖示（亦可使用 Assistant Macros 建立，或兩者混合使用）。
- `Quests`：查看任務資訊（亦可使用 `[quests` 指令開啟）。

### 預設好用的 Hotkeys
- `Ctrl + Q`：重複上一次輸入的文字／指令
- `Ctrl + Shift`：顯示名牌

---

## 5. Admin 起手式與常用指令

### 起手式
1. 用 `[addmenu artifact` 尋找 `Sprinter's Sandals`（快跑鞋）。更可再用 `[props` 修改或新增屬性。(或直接修改角的 flying 為 true)
2. 用 `[addspellbook` 搭配 `[allspells` 製作完整魔法書，再用 `[props` 修改成 100% 免耗材。

### 常用 Admin 指令（不分大小寫）
- `[m tele`
- `[go`
- `[add`
- `[addmenu`
- `[remove`
- `[wipe`
- `[props`
- `[skills`
- `[dupe`
- `[save`
- `[learnallrecipes`
- `[docgen`（執行後會生成包含指令列表的文檔於 `World\docs`）
- `[MapTreasure`
- `[Kill`
- `[Resurrect`
- `[bank`

### 常用 Player 指令
- `[where`
- `[rename {name}`
- `[quests`
- `[autoattack`
- `[bandself`

---

## 6. 座標與地點紀錄

### 較大的空地 - 可以起比城堡還大的房子, 或讓 GM/Admin 辨些甚麼活動。
- `2521 2375 0` (Sosaria)
- `3531 1126 0` (Sosaria)
- `3037 667 0` (Sosaria)
- `1799 610 0` (Sosaria)
- `1301 373 0` (Sosaria)
- `1149 1685 2` (Sosaria)
- `2216 1860 0` (Sosaria)
- `2971 1586 0` (Sosaria)
- `6842 1776 1` (Bottle World)
- `281 479 0` (Isles Dread)
- `1444 2917 2` (Lodoria)

### Champion Idol
- `5522 3390 10` (Ambrosia)
- `5225 3682 10` (Ambrosia)
- `5683 3407 2` (Ambrosia)

### 重要地點與 NPC
- **Druid Guild Master**：位於 `Lodoria > Ranger Outpost`，有販售奇怪的東西。
- **Black Knight**：位於 `Serpent Island`，持有鎖匙 `BlackKnightKey`，可用來打開 Black Knight Vault 的門。
- **Underworld 入口**：位於 `1445 1626 2` (Sosaria)，被大石 `Runic Doorway` 擋住，需使用 `Skull of Baron Almric` 才能打開。
- **Baron Almric** 位於 Sosaria 的 `Baron Almric Tomb`（`4864 2800 0`）。

---

## 7. 趣味筆記

- 遺物 (Relic) : 平時怪物掉落的遺物有多種類型，辨認後會顯示其價值；但除了武器、防具和布料類遺物外，目前未知有哪些 NPC 會收購其他類型的遺物。Admin 可以用 `[addmenu DDRelic` 來生成
- 飾品護身符 (Trinket Talisman): 平時怪物掉落的飾品護身符有多種外觀，目前已知是 50 種!! 。Admin 可以用 `[Add TrinketTalisman]` 來生成
- 露營帳篷 (Camping Tent): 可以傅送到一個獨立的營地, 很適中途休息及整理物品, 然後回到原來的地方。獲得的方法未知, Admin 可用 `[Add CampersTent` 來生成