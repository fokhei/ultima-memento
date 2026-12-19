# 傭兵（Henchman）

## 1. 取得與釋放囚犯

傭兵主要透過在地下城中解救囚犯取得。多數地下城都有低機率生成囚犯鐵籠（**Caged Creature**），且位置通常不明顯，探索時需多加留意。

當你發現被關在籠中的囚犯 `[囚犯名稱] [囚犯頭銜]` 時，他們會哀求你釋放；你可以選擇：

* **不予理會**：任由他們自生自滅。
* **單純釋放**：獲得 `[釋放賞金]` 金幣作為報酬。
* **招募為傭兵**：支付 `[招募費用]` 金幣邀請同行。完成招募後，背包內會出現對應的「**傭兵物品（henchman item）**」。由於生成機率偏低，遇到時通常建議直接招募；招募後需再召喚，才會開始佔用你的跟隨者欄位（**Followers**）。

---

## 2. 傭兵類型與管理員指令

傭兵共分為 **4 種跟隨者類型**：

* **戰士（Fighter）**
* **弓箭手（Archer）**
* **法師（Wizard）**
* **怪物（Monster）**

管理員（Admin）可透過以下指令直接生成對應的傭兵物品：

* `[Add HenchmanFighterItem`
* `[Add HenchmanArcherItem`
* `[Add HenchmanWizardItem`
* `[Add HenchmanMonsterItem`

---

## 3. 傭兵與一般寵物的差異

傭兵是能陪你一同冒險的跟隨者，運作方式與馴服動物相似，但有以下限制與差異：

* **治療**：可使用治療技能（Healing）為傭兵療傷。
* **不可直接轉讓**：無法將處於啟用狀態的傭兵直接轉讓給其他玩家。
* **不可寄養**：無法寄放進馬廄（Stable）。
* **不可建立羈絆**：無法與傭兵進行 Bond（羈絆）。
* **轉讓方式**：雖不能直接轉讓傭兵本體，但將背包中的「傭兵物品」交給他人即可轉移所有權；若物品遭他人取得，傭兵也會隨之歸屬對方。

---

## 4. 召喚、解散與攜帶上限

* **攜帶上限**：同一時間最多只能攜帶 **2 名** 傭兵。
* **召喚地點**：必須在 **客棧（Inn）、酒館（Tavern）或家中（Home）** 等區域才能召喚。
* **物品保管**：召喚後，傭兵會自行保管「傭兵物品」，直到出現以下情況才會回到背包：
1. 傭兵陣亡。
2. 你主動將其解散（Release）。
3. 因長時間缺乏寶物而感到不耐煩並離開。


* **隨時解散**：由於無法寄放馬廄，可在**任何地點**解散（Release），「傭兵物品」會退回背包供日後再召喚。

---

## 5. 薪資、寶物與冒險時間

傭兵會依據你提供的財寶計算可同行時間：

* **計費標準**：每 **5 金幣** 可同行 **1 分鐘**（約每小時 **300 金幣**）。
* **預付上限**：單次最多可預付足以維持 **6 小時** 冒險的費用。
* **付款方式**：可支付金幣、寶石，或可在城鎮商人處高價出售的「稀有物品」。
* **提醒與警告**：每次付款會提示剩餘分鐘數；剩餘約 **5 分鐘** 時，傭兵會抱怨缺乏寶物作為警告，若未及時補充便會離隊並退回物品。
* **時間保留與暫停**：
* 已支付的時間會被記住（例如剩 4 小時解散，再次召喚時仍保留 4 小時）。
* 身處 **酒館、家中、客棧、銀行或露營帳篷** 等區域時，冒險時間不會倒數。



---

## 6. 陣亡與復活

* **陣亡狀態**：戰鬥死亡後，「傭兵物品」會回到背包，且名稱會標示已死亡（Dead）。
* **復活方式**：尋找治療師（Healer）並選擇「僱用（Hire）」，依物品上標示的金額付費後，使用準星游標點擊該「傭兵物品」即可復活。
* **重新召喚**：死亡標示消失後，回到客棧、酒館、銀行或家中即可再次召喚。

---

## 7. 能力、戰鬥與補給

* **移動速度**：騎乘座騎或使用魔法加速時，傭兵會自動跟上。
* **能力計算**：隨玩家角色成長而變強；技能等級為全技能平均值，基礎屬性則依**未受魔法加成**的總屬性分配。
* **職責限制**：僅協助**戰鬥**，不會代為開鎖或拆除陷阱。
* **補給品使用**：
* **繃帶（Bandages）**：交給傭兵後，會視需求自動解毒或療傷。
* **藥水（Potions）**：交給傭兵後會自行飲用並退還空瓶；支援 **治療（Heal）、解毒（Cure）、回復（Rejuvenate）、精力（Refresh）、魔力（Mana）** 藥水。



---

## 8. 可能出現囚犯鐵籠的地下城

| 分類 | 地點名稱 |
| --- | --- |
| **城堡 / 要塞 / 宅邸** | Argentrock Castle, Castle of Dracula, Ice Queen Fortress, Mage Mansion, Stonegate Castle, Tower of Brass, Undersea Castle, Vordo's Castle |
| **地城 / 洞窟 / 礦坑** | Dardin's Pit, Dungeon Ankh, Dungeon Bane, Dungeon Clues, Dungeon Covetous, Dungeon Deceit, Dungeon Despise, Dungeon Destard, Dungeon Doom, Dungeon Exodus, Dungeon Hate, Dungeon Hythloth, Dungeon of the Lich King, Dungeon of the Mad Archmage, Dungeon Rock, Dungeon Scorn, Dungeon Shame, Dungeon Torment, Dungeon Vile, Dungeon Wicked, Dungeon Wrath, Dungeon Wrong, Dungeon of Time Awaits, Morgaelin's Inferno, Pirate Cave, Terathan Keep, Ancient Elven Mine, Ancient Prison, Ancient Pyramid, Ancient Sky Ship, Azure Castle, Cave of Banished Mages, Cave of Fire, Cave of Souls, Cave of the Zuluu, Caverns of Poseidon, City of Embers, City of the Dead, Corrupt Pass, Daemon's Crag, Depths of Carthax Lake, Dragon's Maw, Fires of Hell, Forgotten Halls, Frozen Hells, Glacial Scar, Hall of the Mountain King, Halls of Ogrimar, Halls of Undermountain, Ice Fiend Lair, Isle of the Lich, Kuldara Sewers, Mines of Morinia, Perinian Depths, Ratmen Lair, Ratmen Mines, Scurvy Reef, Stygian Abyss, Undersea Pass, Valley of Dark Druids, Vault of the Black Knight, Volcanic Cave, Vordo's Dungeon |
| **墓穴 / 神殿 / 聖所** | Altar of the Blood God, Blood Temple, Catacombs of Azerok, Crypts of Dracula, Crypts of Kuldar, Flooded Temple, Gargoyle Crypts, Lodoria Catacombs, Mausoleum, Sanctum of Saltmarsh, Serpent Sanctum, Storm Giant Lair, Temple of Osirus, Tomb of Kazibal, Tomb of the Fallen Wizard, Tombs, Zealan Tombs |