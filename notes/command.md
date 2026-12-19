# Commands


### Administrator

| **Command** | **Usage & Description** |
| --- | --- |
| AddonGen | **Usage: AddonGen [<name> [namespace]]**<br>叫出附加元件（addon）腳本產生器視窗（gump）。若搭配 name（以及可選的 namespace）參數使用，會從指定的目標區域產生附加元件腳本。 |
| Admin | **Usage: Admin**<br>開啟一個提供伺服器資訊及管理功能的介面，包含客戶端、帳號與防火牆管理。 |
| Ban | **Usage: Ban**<br>封鎖目標玩家的帳號。 |
| CacheClear | **Usage: CacheClear**<br>清除所有快取。 |
| CacheClear-ChangeUpdateRange | **Usage: CacheClear-ChangeUpdateRange**<br>清除 'ChangeUpdateRange' 快取。 |
| CacheClear-GlobalLightLevel | **Usage: CacheClear-GlobalLightLevel**<br>清除 'GlobalLightLevel' 快取。 |
| CacheClear-MovementAck | **Usage: CacheClear-MovementAck**<br>清除 'MovementAck' 快取。 |
| CacheClear-PingACk | **Usage: CacheClear-PingAck**<br>清除 'PingAck' 快取。 |
| CacheClear-SeasonChange | **Usage: CacheClear-SeasonChange**<br>清除 'SeasonChange' 快取。 |
| ClearFacet | **Usage: ClearFacet**<br>刪除你目前所在地圖層面（facet）上的所有物品與生物。玩家及其背包內容不會被刪除。 |
| CountObjects | **Usage: CountObjects**<br>產生一個記錄檔，詳細列出世界中的所有物品與生物類型。 |
| Decorate | **Usage: Decorate**<br>產生世界裝飾物。 |
| DelAllRegionSpawns | **Usage: DelAllRegionSpawns**<br>刪除所有區域的全部生成物件，並將生成器設為停止運作。 |
| DocGen | **Usage: DocGen**<br>產生 RunUO 說明文件。 |
| DoorGen | **Usage: DoorGen**<br>透過分析地圖來產生門。執行速度較慢。 |
| DumpTimers | **Usage: DumpTimers**<br>產生目前所有執行中計時器（timer）的記錄檔，用於追蹤計時器洩漏問題。 |
| Firewall | **Usage: Firewall**<br>將目標玩家加入防火牆（封鎖的 IP 位址清單）。此指令不會封鎖帳號或踢出玩家。 |
| Freeze | **Usage: Freeze**<br>將目標區域內的動態物品轉為靜態物件。 |
| FreezeMap | **Usage: FreezeMap**<br>將你目前所在地圖上的所有動態物品轉為靜態物件。 |
| Freeze-SetId | **Usage: Freeze-SetId**<br>設定要執行 Freeze（靜態化）的特定物品 ID。 |
| FreezeWorld | **Usage: FreezeWorld**<br>將所有地圖上的動態物品轉為靜態物件。 |
| GenGumpBounds | **Usage: GenGumpBounds**<br>從 `Data Files` 資料夾中客戶端的 Gumpidx.mul 讀取介面圖片尺寸，並寫入 Data/GumpBounds.bin。 |
| GenStealArties | **Usage: GenStealArties**<br>產生可偷竊神器的生成器。 |
| Global | **Usage: Global <command> [condition]**<br>對世界上所有符合條件的物件執行指定指令。可透過選填的條件參數進一步限制物件範圍。 |
| GumpRemoveCoordinate | **Usage: [GumpRemoveCoordinate**<br>開啟依座標移除物件的視窗（Gump）。 |
| GumpRemoveID | **Usage: [GumpRemoveID**<br>開啟依 ID 移除物件的視窗（Gump）。 |
| GumpRemoveRegion | **Usage: [GumpRemoveRegion**<br>開啟在區域內移除物件的視窗（Gump）。 |
| GumpSaveCoordinate | **Usage: [GumpSaveCoordinate**<br>開啟依座標儲存物件的視窗（Gump）。 |
| GumpSaveRegion | **Usage: [GumpSaveRegion**<br>開啟在區域內儲存物件的視窗（Gump）。 |
| helpadmin | **Usage: helpadmin**<br>開啟說明視窗（Help Gump）。 |
| Internal-CountItems | **Usage: Internal-CountItems**<br>計算內部地圖（Internal map）中所有異常孤立物品的數量。 |
| Internal-DeleteOrphans | **Usage: Internal-DeleteOrphans**<br>刪除內部地圖（Internal map）中所有已知有問題的物品。 |
| InvalidQuestItems | **Usage: InvalidQuestItems**<br>提供所有未放置在玩家背包最上層的任務物品概覽。 |
| ItemPrices-ExportCraft | **Usage: ItemPrices-ExportCraft**<br>建立一個自訂 CSV 檔案，詳細列出可製作物品的價格。 |
| ItemPrices-RecreateCraft | **Usage: ItemPrices-RecreateCraft**<br>建立一個詳細列出價格變動的檔案，並產生可供複製貼上的輸出內容。 |
| LanguageStatistics | **Usage: LanguageStatistics**<br>產生一個包含每位玩家（PlayerMobile）語言清單的檔案。 |
| logchests | **Usage: logchests**<br>記錄世界中所有寶箱的位置。 |
| MLQuestsClearSpawners | **Usage: MLQuestsClearSpawners**<br>刪除所有 MLQS 生成器。 |
| MLQuestsGenerate | **Usage: MLQuestsGenerate**<br>強制所有 ML 任務（MLQuests）執行產生邏輯。 |
| MLQuestsInfo | **Usage: MLQuestsInfo**<br>顯示 ML 任務系統的一般資訊，或依類型名稱顯示特定任務的資訊。 |
| Monopoly | **Usage: Monopoly**<br>產生特殊的房屋物品。 |
| MultiGen | **Usage: MultiGen [<name> [namespace]]**<br>叫出附加元件（addon）腳本產生器視窗（gump）。若搭配 name（以及可選的 namespace）參數使用，會從指定的目標區域產生附加元件腳本。 |
| OreVein-Build | **Usage: OreVein-Build <MapId> | NULL**<br>為所有地圖建立生成器，除非有指定 `MapId`。 |
| OreVein-Clear | **Usage: OreVein-Clear**<br>清除所有由 OreVeinEngine 自動建立的實體。 |
| OreVein-ExportData | **Usage: OreVein-ExportData <MapId> | NULL**<br>匯出所有地圖的 XML 設定，除非有指定 `MapId`。 |
| OreVein-ExportMarkers | **Usage: OreVein-ExportMarkers <MapId> | NULL**<br>將所有地圖的候選位置清單匯出為 ClassicUO 的客戶端標記，除非有指定 `MapId`。 |
| OreVein-LoadData | **Usage: OreVein-LoadData <MapId> | NULL**<br>匯入所有地圖的 XML 設定，除非有指定 `MapId`。 |
| OreVein-Restart | **Usage: OreVein-Restart <DelaySeconds>**<br>重新啟動 OreVeinEngine 計時器，並設定在 `DelaySeconds` 秒後執行。 |
| ProfileWorld | **Usage: ProfileWorld**<br>印出世界檔案中每種物件類型的序列化資料量。 |
| pscount | **Usage: pscount**<br>計算 PremiumSpawners 的數量。 |
| RebuildCategorization | **Usage: RebuildCategorization**<br>重建 Add 指令所使用的分類資料檔。 |
| RemoveStealArties | **Usage: RemoveStealArties**<br>移除可偷竊神器生成器，以及所有尚未被偷走的可偷竊神器。 |
| RespawnAllRegions | **Usage: RespawnAllRegions**<br>重新生成所有區域的物件，並將生成器設為運作中。 |
| RunUOSpawnerExporter | **Usage: RunUOSpawnerExporter**<br>Alias: RSE<br>將 RunUO 生成器轉換為 PremiumSpawners。 |
| Save | **Usage: Save**<br>儲存世界存檔。 |
| SaveAllQuests | **Usage: SaveAllQuests [saveEnabled=true]**<br>允許開啟或關閉所有任務的序列化（存檔）功能。 |
| SaveBG | **Usage: BackgroundSave**<br>Aliases: BGSave, SaveBG<br>儲存世界存檔，並在背景寫入磁碟。 |
| SaveQuest | **Usage: SaveQuest <type> [saveEnabled=true]**<br>允許開啟或關閉特定任務的序列化（存檔）功能。 |
| SetProfiles | **Usage: SetProfiles [true | false]**<br>啟用、停用或切換核心封包與計時器的效能分析（profiling）狀態。 |
| SetSaves | **Usage: SetSaves <true | false>**<br>啟用或停用伺服器自動存檔。 |
| SHTelGen | **Usage: SHTelGen**<br>產生索倫蟻穴（Solen Hives）的傳送門。 |
| SignGen | **Usage: SignGen**<br>在所有地圖層面（facets）產生世界／商店招牌。 |
| SpawnGen | **Usage: SpawnGen [<filename>]||[unload <id>]||[remove <region>|<rect>]||[save <region>|<rect>][savebyhand][cleanfacet]**<br>複合式指令，用於產生與移除生成器。 |
| SpecialExport | **Usage: SpecialExport [string filename]**<br>Alias: SpcEx<br>將特殊靜態物件匯出至 cfg 裝飾設定檔。 |
| StartAllRegionSpawns | **Usage: StartAllRegionSpawns**<br>將所有區域的區域生成器設為運作中。 |
| StaticExport | **Usage: StaticExport [string filename]**<br>Alias: StaEx<br>將靜態物件匯出至 cfg 裝飾設定檔。 |
| StopAllRegionSpawns | **Usage: StopAllRegionSpawns**<br>將所有區域的區域生成器設為停止運作。 |
| TestStock | **Usage: TestStock**<br>新增商店清單中所有可用的物品。 |
| TraceExpanded | **Usage: TraceExpanded**<br>產生一個記錄檔，描述所有使用擴充記憶體的物品。 |
| TraceInternal | **Usage: TraceInternal**<br>產生一個記錄檔，描述 'internal' 地圖中的所有物品。 |
| Unfreeze | **Usage: Unfreeze**<br>將目標區域內的靜態物件轉為動態物品。 |
| UnfreezeMap | **Usage: UnfreezeMap**<br>將你目前所在地圖上的所有靜態物件轉為動態物品。 |
| UnfreezeWorld | **Usage: UnfreezeWorld**<br>將所有地圖上的靜態物件轉為動態物品。 |
| ValidateName | **Usage: ValidateName**<br>檢查指定名稱的 NameValidation（名稱驗證）結果。 |
| weather | **Usage: weather**<br>告訴你目前的世界天氣模式。 |
| world | **Usage: world**<br>告訴你目前身處哪個世界。 |
| WriteProfiles | **Usage: WriteProfiles**<br>產生包含效能診斷資訊的記錄檔。 |



### Seer

| **Command** | **Usage & Description** |
| --- | --- |
| UpdateStatistics | **Usage: UpdateStatistics**<br>更新伺服器統計資料。 |



### Game Master

| **Command** | **Usage & Description** |
| --- | --- |
| Add | **Usage: Add [<name> [params] [set {<propertyName> <value> ...}]]**<br>依名稱在目標位置新增物品或 NPC。可選填建構子參數與屬性設定清單。若未指定任何參數，則會開啟分類新增選單。 |
| AddDoor | **Usage: AddDoor**<br>顯示一個可以互動式新增門的選單。 |
| AddMenu | **Usage: AddMenu [searchString]**<br>開啟新增選單，並可選填初始搜尋字串。此選單可讓你搜尋物品或生物並互動式地新增它們。 |
| AddToPack | **Usage: AddToPack <name> [params] [set {<propertyName> <value> ...}]**<br>Alias: AddToCont<br>依名稱將物品新增至目標玩家／NPC 的背包或目標容器中。可選填建構子參數與屬性設定清單。 |
| AddTrap | **Usage: AddTrap**<br>顯示一個可以互動式新增陷阱的選單。 |
| AllSpells | **Usage: AllSpells**<br>將目標魔法書填滿所有法術捲軸。 |
| Animate | **Usage: Animate <action> <frameCount> <repeatCount> <forward> <repeat> <delay>**<br>讓你的角色執行指定的動作動畫。 |
| Area | **Usage: Area <command> [condition]**<br>Alias: Group<br>對目標區域內所有符合條件的物件執行指令。可透過選填的條件參數進一步限制物件範圍。 |
| avatar-draft-ban | **Usage: avatar-draft-ban <skill>**<br>防止指定的技能出現在 Avatar Draft 模式的選項中。 |
| avatar-draft-unban | **Usage: avatar-draft-unban <skill>**<br>解除對指定技能的禁用，使其能重新出現在 Avatar Draft 模式的選項中。 |
| Bank | **Usage: Bank**<br>開啟指定目標的銀行保險箱。 |
| BCast | **Usage: BCast <text>**<br>Aliases: B, BC<br>向所有線上玩家廣播訊息。 |
| BringToPack | **Usage: BringToPack**<br>將目標物品移動到你的背包中。 |
| ChainLink | **Usage: ChainLink**<br>將兩扇以上的目標門連鎖連結在一起。 |
| Condition | **Usage: Condition <condition>**<br>檢查指定條件是否符合目標物件。 |
| Contained | **Usage: Contained <command> [condition]**<br>對目標容器內的所有子物品執行指令。可透過選填的條件參數進一步限制物件範圍。 |
| Count | **Usage: Count**<br>計算指令修飾符將會作用的物件數量。通常搭配條件參數使用。 |
| Delete | **Usage: Delete**<br>Alias: Remove<br>刪除目標物品或生物（不會刪除玩家）。 |
| DelRegionSpawns | **Usage: DelRegionSpawns [<region name>]**<br>刪除你所在區域（或指定區域）的所有生成物件，並將生成器設為停止運作。 |
| DesignInsert | **Usage: DesignInsert**<br>將多個目標物品插入可自訂房屋的設計中。 |
| Dismount | **Usage: Dismount**<br>強制目標下馬（解除騎乘狀態）。 |
| Dupe | **Usage: Dupe [amount]**<br>複製目標物品。 |
| DupeInBag | **Usage: DupeInBag <count>**<br>在物品目前的位置複製指定數量（count）的該物品。 |
| Flip | **Usage: Flip**<br>翻轉／旋轉物品方向。 |
| ForgetAllRecipes | **Usage: ForgetAllRecipes**<br>讓玩家忘記所有已學會的配方。 |
| GetFollowers | **Usage: GetFollowers**<br>將目標玩家的所有寵物傳送到你的位置。 |
| GetSkill | **Usage: GetSkill <name>**<br>取得目標生物指定名稱的技能數值。 |
| GetSkillCap | **Usage: GetSkillCap <name>**<br>取得目標生物指定名稱的技能上限。 |
| GlobalLight | **Usage: GlobalLight <value>**<br>設定目前的全域光照等級。 |
| HWInfo | **Usage: HWInfo**<br>顯示目標玩家的硬體資訊。 |
| Immortal | **Usage: Immortal**<br>將 blessed（無敵／祝福）屬性設為 true。 |
| Inn | **Usage: Inn**<br>開啟指定目標的旅館房間（inn room）。 |
| Interface | **Usage: Interface [view <properties ...>]**<br>開啟與符合條件物件互動的介面。通常搭配條件參數使用。 |
| Invul | **Usage: Invul**<br>將 blessed（無敵／祝福）屬性設為 true。 |
| Kick | **Usage: Kick**<br>斷開目標玩家的連線（踢出伺服器）。 |
| Kill | **Usage: Kill**<br>殺死目標玩家或 NPC。 |
| LearnAllRecipes | **Usage: LearnAllRecipes**<br>教導玩家所有可用的配方。 |
| Link | **Usage: Link**<br>將兩扇目標門連結在一起。 |
| Mortal | **Usage: Mortal**<br>將 blessed（無敵／祝福）屬性設為 false。 |
| Move | **Usage: Move**<br>重新定位／移動目標物品或生物。 |
| NoInvul | **Usage: NoInvul**<br>將 blessed（無敵／祝福）屬性設為 false。 |
| Online | **Usage: Online <command> [condition]**<br>對所有目前登入線上的生物執行指令。可透過選填的條件參數進一步限制物件範圍。 |
| OpenBrowser | **Usage: OpenBrowser <url>**<br>Alias: OB<br>開啟目標玩家的網頁瀏覽器並前往指定網址。 |
| OreVein-DebugMe | **Usage: OreVein-DebugMe**<br>評估你目前的位置，以判斷是否為有效位置。 |
| PrivSound | **Usage: PrivSound <index>**<br>對指定目標播放音效。 |
| RefreshHouse | **Usage: RefreshHouse**<br>刷新目標房屋的招牌狀態。 |
| Region | **Usage: Region <command> [condition]**<br>對你目前所在區域內所有符合條件的生物執行指令。可透過選填的條件參數進一步限制物件範圍。 |
| ResetQuestTimers | **Usage: ResetQuestTimers**<br>重置目標生物的任務冷卻時間。 |
| RespawnRegion | **Usage: RespawnRegion [<region name>]**<br>重新生成你所在區域（或指定區域）的物件，並將生成器設為運作中。 |
| Restock | **Usage: Restock**<br>手動為目標商人補貨，將其販售的所有物品數量補充至最大值。此操作也會觸發最大數量調整演算法。 |
| Resurrect | **Usage: Resurrect**<br>Alias: Res<br>復活目標鬼魂。 |
| SetAllSkills | **Usage: SetAllSkills <name> <value>**<br>設定目標生物的所有技能數值。 |
| SetSkill | **Usage: SetSkill <name> <value>**<br>依名稱設定目標生物的單一技能數值。 |
| SetSkillCap | **Usage: SetSkillCap <name> <value>**<br>依名稱設定目標生物的技能上限。 |
| ShaveBeard | **Usage: ShaveBeard**<br>將 FacialHairItemID（鬍鬚）屬性設為 0。 |
| ShaveHair | **Usage: ShaveHair**<br>將 HairItemID（頭髮）屬性設為 0。 |
| Shoppe-Disable | **Usage: Shoppe-Disable**<br>停用 Shoppe 系統，直到伺服器重新啟動。 |
| Shoppe-Enable | **Usage: Shoppe-Enable**<br>啟用 Shoppe 系統。 |
| Shoppe-Order-Export | **Usage: Shoppe-Order-Export**<br>將目標 Shoppe 的唯一訂單清單寫入控制台（Console）。 |
| Shoppe-Order-Export-All | **Usage: Shoppe-Order-Export-All**<br>將所有 Shoppe 的唯一訂單清單寫入控制台（Console）。 |
| Shoppe-Status | **Usage: Shoppe-Status**<br>取得 Shoppe 系統的啟用狀態。 |
| Sound | **Usage: Sound <index> [toAll=true]**<br>向你周圍 12 格內的玩家播放音效。toAll 參數決定是播放給所有人，還是僅播放給看得到你的玩家。 |
| SpawnEditor | **Usage: SpawnEditor**<br>Alias: Editor<br>用於尋找與編輯生成器。 |
| SpeechLog | **Usage: SpeechLog**<br>開啟指定目標的對話記錄。 |
| Squelch | **Usage: Squelch**<br>將 squelched（禁言）屬性設為 true。 |
| StartRegionSpawns | **Usage: StartRegionSpawns [<region name>]**<br>將你所在區域（或指定區域）的區域生成器設為運作中。 |
| StopRegionSpawns | **Usage: StopRegionSpawns [<region name>]**<br>將你所在區域（或指定區域）的區域生成器設為停止運作。 |
| Tile | **Usage: Tile <name> [params] [set {<propertyName> <value> ...}]**<br>依名稱在目標矩形範圍內鋪設物品或 NPC。可選填建構子參數與屬性設定清單。 |
| TileRXYZ | **Usage: TileRXYZ <x> <y> <w> <h> <z> <name> [params] [set {<propertyName> <value> ...}]**<br>依名稱在指定的矩形範圍內鋪設物品或 NPC，(x, y) 參數是相對於你角色的位置。可選填建構子參數與屬性設定清單。 |
| TileXYZ | **Usage: TileXYZ <x> <y> <w> <h> <z> <name> [params] [set {<propertyName> <value> ...}]**<br>依名稱在指定的矩形範圍內鋪設物品或 NPC。可選填建構子參數與屬性設定清單。 |
| TileZ | **Usage: TileZ <z> <name> [params] [set {<propertyName> <value> ...}]**<br>依名稱在目標矩形範圍內的固定 Z 軸高度鋪設物品或 NPC。可選填建構子參數與屬性設定清單。 |
| Unsquelch | **Usage: Unsquelch**<br>將 squelched（禁言）屬性設為 false。 |
| ViewEquip | **Usage: ViewEquip**<br>列出目標生物的裝備。在清單中你可以移動、刪除或開啟屬性（props）視窗。 |
| ViewHouses | **Usage: ViewHouses**<br>顯示列出目標玩家所有房屋的選單。選單中還包含房屋詳細資訊，以及前往房屋、開啟房屋選單與拆除房屋的選項。 |
| ViewMLContext | **Usage: ViewMLContext**<br>開啟目標生物的 ML 任務上下文資訊。 |
| ViewQuests | **Usage: ViewQuests**<br>顯示目標生物的任務概覽。 |
| Wipe | **Usage: Wipe**<br>清除目標矩形範圍內的所有物品與 NPC。 |
| WipeItems | **Usage: WipeItems**<br>清除目標矩形範圍內的所有物品。 |
| WipeMultis | **Usage: WipeMultis**<br>清除目標矩形範圍內的所有多格結構物件（multis，如房屋、船隻）。 |
| WipeNPCs | **Usage: WipeNPCs**<br>清除目標矩形範圍內的所有 NPC。 |



### Counselor

| **Command** | **Usage & Description** |
| --- | --- |
| AreaLog | **Usage: AreaLog**<br>記錄一個區域的 x 與 y 座標。 |
| AutoPageNotify | **Usage: AutoPageNotify**<br>Alias: APN<br>切換你的自動回報通知（auto-page-notify）狀態。 |
| Batch | **Usage: Batch**<br>允許同時執行多個指令。 |
| BodyValues | **Usage: BodyValues**<br>將目標的外觀數值（body value）增加 1。 |
| Builders | **Usage: Builders**<br>用於建造特定內容的大型指令。 |
| BuildWorld | **Usage: BuildWorld**<br>清理並重建世界，但保留玩家資料完整無缺。 |
| Cast | **Usage: Cast <name>**<br>依名稱施放法術。 |
| Client | **Usage: Client**<br>開啟指定玩家的客戶端視窗選單（gump）。 |
| DropHolding | **Usage: DropHolding**<br>放下目標玩家手上拿著的物品（如果有）。物品會被放入其背包，若背包已滿則放在腳下。 |
| Echo | **Usage: Echo <text>**<br>將文字（text）作為系統訊息傳送顯示。 |
| FaceLog | **Usage: FaceLog**<br>記錄呼叫者的 x、y、z 座標以及所在的地圖。 |
| FindBoat | **Usage: FindBoat**<br>尋找世界中的所有船隻。 |
| Get | **Usage: Get <propertyName>**<br>依名稱取得目標物件的一或多個屬性值。 |
| GetType | **Usage: GetType**<br>取得目標物件的類型名稱。 |
| Go | **Usage: Go [name | serial | (x y [z]) | (deg min (N | S) deg min (E | W))]**<br>無參數時會開啟前往（go）選單。單一參數（name）會移動至該區域的傳送點；若為數值（serial）則移動至該物件。兩或三個參數（x y [z]）會移動至該座標。六個參數時則會前往六分儀座標的大約位置。 |
| GuildProps | **Usage: GuildProps**<br>開啟選單以檢視及編輯目標玩家或公會石的公會屬性。若啟用新公會系統，也會叫出公會視窗。 |
| Hide | **Usage: Hide**<br>讓目標生物在一陣煙霧中消失（隱身）。 |
| HueGear | **Usage: HueGear <hue>**<br>將你穿戴的裝備染成指定的顏色代碼（hue）。 |
| Increase | **Usage: Increase {<propertyName> <offset> ...}**<br>Alias: Inc<br>將指定屬性的數值增加指定的偏移量（offset）。 |
| Light | **Usage: Light <level>**<br>設定你當地的光照等級。 |
| MapTreasure | **Usage: MapTreasure**<br>給你一張藏寶圖。 |
| Multi | **Usage: Multi <command>**<br>Alias: m<br>對多個選取的目標物件執行指令。 |
| Pages | **Usage: Pages**<br>開啟玩家回報佇列選單（page queue）。 |
| PointLog | **Usage: PointLog**<br>記錄呼叫者的 x、y、z 座標以及所在的地圖。 |
| Props | **Usage: Props [serial]**<br>開啟選單以檢視及編輯目標（或指定序號）物件的所有屬性。 |
| RecordItems | **Usage: RecordItems**<br>記錄目前區域內所有不可移動的物品，並將其儲存為 txt 檔案。 |
| Scan | **Usage: Scan**<br>允許管理團隊快速連續地傳送到各個線上玩家身邊。 |
| Self | **Usage: Self <command>**<br>對下達指令的玩家本人執行指令。 |
| Serial | **Usage: Serial <serial> <command>**<br>依序號（serial）對單一物件執行指令。 |
| Set | **Usage: Set <propertyName> <value> [...]**<br>依名稱設定目標物件的一或多個屬性值。 |
| Single | **Usage: Single <command>**<br>對單一目標物件執行指令，效果與直接下達指令相同。 |
| Skills | **Usage: Skills**<br>開啟選單以檢視或編輯目標生物的技能。 |
| SMsg | **Usage: SMsg <text>**<br>Aliases: S, SM<br>向所有線上的管理人員廣播訊息。 |
| SpawnerCatalog | **Usage: SpawnerCatalog**<br>記錄生成器的 x、y、z 座標以及所在區域。 |
| SpeedBoost | **Usage: SpeedBoost [true|false]**<br>為指令呼叫者啟用移動加速。可透過參數停用。 |
| Stats | **Usage: Stats**<br>檢視伺服器的部分統計資訊。 |
| Stuck | **Usage: Stuck**<br>開啟城鎮選單，用於傳送卡住的生物。 |
| TargetLog | **Usage: TargetLog**<br>記錄呼叫者的 x、y、z 座標以及所在的地圖。 |
| Teleport | **Usage: Teleport**<br>Alias: Tele<br>將你的角色傳送到目標位置。 |
| Tell | **Usage: Tell "text"**<br>傳送系統訊息給目標玩家。 |
| Unhide | **Usage: Unhide**<br>讓目標生物在一陣煙霧中現身。 |
| Vis | **Usage: Vis**<br>將目標玩家加入或移出你的可見清單（visibility list）。清單上的任何人無論你是否隱身都能隨時看到你。 |
| VisClear | **Usage: VisClear**<br>將所有人從你的可見清單中移除。 |
| VisList | **Usage: VisList**<br>顯示你可見清單中所有人的名稱。 |
| WhoList | **Usage: WhoList [filter]**<br>Alias: Who<br>列出所有連線中的客戶端，可選填名稱篩選條件。 |



### Player

| **Command** | **Usage & Description** |
| --- | --- |
| abilitynames | **Usage: abilitynames**<br>啟用或停用工具列上的武器特殊技名稱顯示。 |
| ancient | **Usage: ancient**<br>在魔法書或背包之間切換遠古魔法（ancient magic）。 |
| autoattack | **Usage: autoattack**<br>啟用或停用受到攻擊時自動反擊。 |
| AutoLoot | **Usage: AutoLoot**<br>立即手動執行自動拾取功能。 |
| avatar-draft-enable | **Usage: avatar-draft-enable**<br>為玩家啟用 Avatar 狀態與 Draft 模式。 |
| avatar-enable | **Usage: avatar-enable**<br>為玩家啟用 Avatar 狀態。 |
| avatar-shop | **Usage: avatar-shop**<br>為玩家開啟 Avatar 商店。 |
| barbaric | **Usage: barbaric**<br>啟用或停用野蠻人（barbaric）遊玩風格。 |
| combatbar | **Usage: combatbar**<br>開啟戰鬥快捷列（Combat Bar）。 |
| Commands | **Usage: Commands**<br>列出所有可用的指令。 |
| corpse | **Usage: corpse**<br>引導角色前往自己屍體的位置。 |
| corpseclear | **Usage: corpseclear**<br>移除你在世界中的所有屍體。 |
| e | **Usage: <sound>**<br>精簡版表情動作（EmoteMini），單一指令即可搭配音效、文字與可能的動作動畫！ |
| EApocalypse | **Usage: EApocalypse**<br>施放元素啟示錄（Elemental Apocalypse）。 |
| EArmor | **Usage: EArmor**<br>施放元素護甲（Elemental Armor）。 |
| EBarrage | **Usage: EBarrage**<br>施放元素彈幕（Elemental Barrage）。 |
| EBlast | **Usage: EBlast**<br>施放元素衝擊（Elemental Blast）。 |
| EBolt | **Usage: EBolt**<br>施放元素箭（Elemental Bolt）。 |
| ECall | **Usage: ECall**<br>施放元素召喚（Elemental Call）。 |
| EDevastation | **Usage: EDevastation**<br>施放元素毀滅（Elemental Devastation）。 |
| EEcho | **Usage: EEcho**<br>施放元素迴響（Elemental Echo）。 |
| EFall | **Usage: EFall**<br>施放元素墜落（Elemental Fall）。 |
| EField | **Usage: EField**<br>施放元素領域（Elemental Field）。 |
| EFiend | **Usage: EFiend**<br>施放元素惡魔（Elemental Fiend）。 |
| EForce | **Usage: EForce**<br>施放元素之力（Elemental Force）。 |
| EGate | **Usage: EGate**<br>施放元素之門（Elemental Gate）。 |
| EHavoc | **Usage: EHavoc**<br>施放元素浩劫（Elemental Havoc）。 |
| EHold | **Usage: EHold**<br>施放元素定身（Elemental Hold）。 |
| ELord | **Usage: ELord**<br>施放元素領主（Elemental Lord）。 |
| EMend | **Usage: EMend**<br>施放元素治癒（Elemental Mend）。 |
| emote | **Usage: <sound>**<br>表情動作（Emote），單一指令即可搭配音效、文字與可能的動作動畫！ |
| EPain | **Usage: EPain**<br>施放元素劇痛（Elemental Pain）。 |
| EProtection | **Usage: EProtection**<br>施放元素防護（Elemental Protection）。 |
| EPurge | **Usage: EPurge**<br>施放元素淨化（Elemental Purge）。 |
| ERestoration | **Usage: ERestoration**<br>施放元素復原（Elemental Restoration）。 |
| ERune | **Usage: ERune**<br>施放元素符文（Elemental Rune）。 |
| ESanctuary | **Usage: ESanctuary**<br>施放元素聖域（Elemental Sanctuary）。 |
| ESoul | **Usage: ESoul**<br>施放元素之魂（Elemental Soul）。 |
| ESpirit | **Usage: ESpirit**<br>施放元素精靈（Elemental Spirit）。 |
| ESteed | **Usage: ESteed**<br>施放元素戰馬（Elemental Steed）。 |
| EStorm | **Usage: EStorm**<br>施放元素風暴（Elemental Storm）。 |
| EStrike | **Usage: EStrike**<br>施放元素打擊（Elemental Strike）。 |
| ESummon | **Usage: ESummon**<br>施放元素召喚物（Elemental Summon）。 |
| evil | **Usage: evil**<br>啟用或停用邪惡（evil）遊玩風格。 |
| EVoid | **Usage: EVoid**<br>施放元素虛空（Elemental Void）。 |
| EWall | **Usage: EWall**<br>施放元素之牆（Elemental Wall）。 |
| EWarp | **Usage: EWarp**<br>施放元素躍遷（Elemental Warp）。 |
| feats | **Usage: achievements**<br>Aliases: achievement, feats<br>為自己或目標玩家開啟成就（Achievements）視窗。 |
| HelpInfo | **Usage: HelpInfo [<command>]**<br>提供指定指令的說明資訊；若未指定參數，則顯示包含所有指令的視窗。 |
| ixp | **Usage: itemexp**<br>檢視物品經驗值與點數。 |
| loot | **Usage: loot**<br>讓你設定自動拾取規則。 |
| magicgate | **Usage: magicgate**<br>引導角色前往最近的魔法傳送門。 |
| mex | **Usage: mex**<br>呼叫你的自訂視窗（custom gump）。 |
| MOTD | **Usage: MOTD**<br>叫出今日訊息（Message Of The Day）選單。 |
| music | **Usage: music**<br>開啟音樂播放清單與播放器。 |
| musical | **Usage: musical**<br>啟用或停用地城中播放的音樂類型。 |
| OrderBy-Graphic | **Usage: OrderBy-Graphic [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依物品圖示（Graphic）升冪排列。 |
| OrderBy-Hue | **Usage: OrderBy-Hue [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依物品顏色（Hue）升冪排列。 |
| OrderBy-Name | **Usage: OrderBy-Name [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依物品名稱（Name）升冪排列。 |
| OrderBy-Size | **Usage: OrderBy-Size [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依物品尺寸（Size）升冪排列。 |
| OrderBy-Slayer | **Usage: OrderBy-Slayer [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依武器屠殺屬性（Slayer）升冪排列。 |
| OrderBy-Weight | **Usage: OrderBy-Weight [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>依物品重量（Weight）降冪排列。 |
| Organize | **Usage: Organize [<Horizontal_Space> | NULL] [<Vertical_Space> | NULL]**<br>Alias: OrganizeMe<br>將目標容器及其所有內容物整理分類到獨立的袋子中。 |
| oriental | **Usage: oriental**<br>啟用或停用東方（oriental）遊玩風格。 |
| Password | **Usage: Password <newPassword> <repeatPassword>**<br>更改下達指令玩家帳號的密碼。 |
| poisons | **Usage: poisons**<br>啟用或停用經典用毒系統。 |
| private | **Usage: private**<br>啟用或停用城鎮公告員（town crier）的隱私模式。 |
| quests | **Usage: quests**<br>開啟任務視窗（Quest Gump）。 |
| quickbar | **Usage: quickbar**<br>開啟快捷列（Quick Bar）。 |
| regbar | **Usage: regbar**<br>開啟藥材欄（Reagent Bar）。 |
| regclose | **Usage: regclose**<br>關閉藥材欄（Reagent Bar）。 |
| ReleaseSummons | **Usage: ReleaseSummons**<br>釋放玩家所控制的所有召喚物。 |
| Rename | **Usage: Rename <new name>**<br>重新命名目標容器。 |
| SetFifthAbility | **Usage: SetFifthAbility**<br>Alias: Set5<br>將武器的第五個特殊技設為啟用。 |
| SetFourthAbility | **Usage: SetFourthAbility**<br>Alias: Set4<br>將武器的第四個特殊技設為啟用。 |
| SetPrimaryAbility | **Usage: SetPrimaryAbility**<br>Alias: Set1<br>將武器的第一個（主要）特殊技設為啟用。 |
| SetSecondaryAbility | **Usage: SetSecondaryAbility**<br>Alias: Set2<br>將武器的第二個（次要）特殊技設為啟用。 |
| SetThirdAbility | **Usage: SetThirdAbility**<br>Alias: Set3<br>將武器的第三個特殊技設為啟用。 |
| sheathe | **Usage: sheathe**<br>啟用或停用武器自動收鞘功能。 |
| skill | **Usage: skill**<br>向玩家顯示遊戲中各項技能的定義說明。 |
| skilllist | **Usage: skilllist**<br>顯示玩家想要追蹤觀察的技能清單。 |
| SkillName | **Usage: SkillName <name>**<br>設定角色對外顯示的技能稱號……無論實際熟練度為何。 |
| SpecialAttacksDisplay | **Usage: SpecialAttacksDisplay**<br>Alias: SAD<br>開啟你的武器特殊攻擊顯示介面。 |
| spellhue | **Usage: spellhue [<name>]**<br>更改魔法法術特效的預設顏色。 |
| Spells_Ancient | **Usage: Spells_Ancient**<br>列出遠古（Ancient）法術的施法指令。 |
| Spells_Bard | **Usage: Spells_Bard**<br>列出吟遊詩人（Bard）法術的施法指令。 |
| Spells_DeathKnight | **Usage: Spells_DeathKnight**<br>列出死亡騎士（Death Knight）法術的施法指令。 |
| Spells_HolyMan | **Usage: Spells_HolyMan**<br>列出聖者（Holy Man）法術的施法指令。 |
| Spells_Jedi | **Usage: Spells_Jedi**<br>列出絕地（Jedi）法術的施法指令。 |
| Spells_Jester | **Usage: Spells_Jester**<br>列出弄臣（Jester）法術的施法指令。 |
| Spells_Mystic | **Usage: Spells_Mystic**<br>列出秘術師（Mystic）法術的施法指令。 |
| Spells_Shinobi | **Usage: Spells_Shinobi**<br>列出忍者（Shinobi）法術的施法指令。 |
| Spells_Syth | **Usage: Spells_Syth**<br>列出西斯（Syth）法術的施法指令。 |
| Statistics | **Usage: Statistics**<br>顯示伺服器統計資料。 |
| status | **Usage: status**<br>開啟角色屬性視窗（Stats Gump）。 |
| SuppressSystemMessages | **Usage: SuppressSystemMessages**<br>啟用後，每條系統訊息都會被替換為 '!'。 |
| SuppressTooltips | **Usage: SuppressTooltips**<br>啟用或停用商人工具提示（tooltips）。 |
| Temptations | **Usage: Temptations**<br>取得目標角色的誘惑值（Temptations）。 |
| UseSkill | **Usage: UseSkill <skill name>**<br>依名稱使用技能。 |
| VendorGold | **Usage: VendorGold**<br>啟用或停用交易時的商人金幣安全保護機制。 |
| wealth | **Usage: wealth**<br>開啟財富追蹤欄（Wealth Tracking Bar）。 |
| Where | **Usage: Where**<br>告訴下達指令的玩家他目前的座標、區域名稱與地圖層面（facet）。 |