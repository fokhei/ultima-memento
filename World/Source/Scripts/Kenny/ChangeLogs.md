# Kenny's Change Logs

- [feature] options for quick loot
    - double click looting on Corpse / DungeonChest / LandChest  

- [feature] update ScriptCompiler with Roslyn csc.exe using latest C# langversion 

- [feature] options for drop RandomRune on loot

- [feature] premarked recallrunes and runebooks
    - new item `RandomRune` for 135 open locations
    - new bundle `All_Runebooks`
    - new Gachapon for RandomRune

- [feature] options of non-gold currency for loot pack

- [feature] GoGump improvement
    - rearrange categories
    - fix name and locations
    - adjust gump size

- [feature] CategorizedAddGump: Bundles

- [feature] type specify of HalloweenCostume

- [fix] remove hardcode limitations
    - S_StatGainDelay
    - S_SkillBoost

- [feature] options for delay of the war quest

- [feature] options for summon henchmen anywhere

- [feature] options for npc who teach secondary skills

- [feature] options for mix spell

- [fix] Creature in zero locaiton bug

- [feature] CategorizedAddGump: mobile section improvement
    - re-design the mobiles catagery

- [feature] CategorizedAddGump: items section improvement
    - re-design the items catagery

- [feature] GenCategorization improvement
    - alias command `[gencat]`
    - supports the use of `#` as a comment in cfg
    - supports the use of the `!` prefix in cfg to indicate temporary exclusion
    - supports the use of the `!!` prefix in cfg to indicate permanent exclusion
    - supports using directories without brackets in cfg files (no class directories)
    - blank lines in cfg files no longer cause errors; they are simply skipped
    - empty classes in cfg files are no longer processed; they are simply skipped

- [fix] Add AddGump
    - remove non-existent items and mobiles

- [feature] GoGump improvement
    - re-open GoGump after click
    - add 3 Champion Idol locations 

- [feature] CategorizedAddGump improvement
    - fix no hue bug
    - use `[m add` command
    - size adjustment

- [feature] AddGump improvement
    - render items preview
    - allow empty string keyword
    - options for seach Items or Mobiles only
    - show result and page 
    - jump to specify page
    