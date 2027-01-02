using System;

namespace Server
{
    //  Kenny 的自訂功能設定
    
    public static class KConfig
	{

        // 是否啟用混合法術（Elementalisam / Magery / Necromancy）
        public static bool EnableMixSpells = true; 

        // 是否啟用 NPC 教授次要技能
        public static bool EnableNpcTeachSecondarySkills = true; 

         // 是否允許在任何地方召喚僱傭兵
        public static bool SummonHenchmanAnyWhere = true;

        // 任務 "The War" (鐵匠武器配方任務) 重接間距
        public static TimeSpan TheWarQuestRestartDelay = TimeSpan.FromMinutes(1);


        // 是否啟用金幣以外的貸幣 (DDGemstones, DDGoldNuggets, DDSilver, DDCopper )
        public static bool EnableExtraCurrency = false;


        // 是否啟用 RandomRune
        public static bool EnableRandomRune = true;

        // 是否啟用 double click looting (Corpse / DungeonChest / LandChest)
        public static bool EnableQuickLoot = true;
    }

}