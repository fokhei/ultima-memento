using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Artifacts : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Artifacts()
        {
            m_Opened = false;
            Name = "Artifacts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                
                DropItem(new Artifact_AchillesShield());
                DropItem(new Artifact_AchillesSpear());
                DropItem(new Artifact_AcidProofRobe());
                DropItem(new Artifact_Aegis());
                DropItem(new Artifact_AegisOfGrace());
                DropItem(new Artifact_AilricsLongbow());
                DropItem(new Artifact_AlchemistsBauble());
                DropItem(new Artifact_ANecromancerShroud());
                DropItem(new Artifact_AngelicEmbrace());
                DropItem(new Artifact_AngeroftheGods());
                DropItem(new Artifact_Annihilation());
                DropItem(new Artifact_ArcaneArms());
                DropItem(new Artifact_ArcaneCap());
                DropItem(new Artifact_ArcaneGloves());
                DropItem(new Artifact_ArcaneGorget());
                DropItem(new Artifact_ArcaneLeggings());
                DropItem(new Artifact_ArcaneShield());
                DropItem(new Artifact_ArcaneTunic());
                DropItem(new Artifact_ArcanicRobe());
                DropItem(new Artifact_ArcticBeacon());
                DropItem(new Artifact_ArcticDeathDealer());
                DropItem(new Artifact_ArmorOfFortune());
                DropItem(new Artifact_ArmorOfInsight());
                DropItem(new Artifact_ArmorOfNobility());
                DropItem(new Artifact_ArmsOfAegis());
                DropItem(new Artifact_ArmsOfFortune());
                DropItem(new Artifact_ArmsOfInsight());
                DropItem(new Artifact_ArmsOfNobility());
                DropItem(new Artifact_ArmsOfTheFallenKing());
                DropItem(new Artifact_ArmsOfTheHarrower());
                DropItem(new Artifact_ArmsOfToxicity());
                DropItem(new Artifact_AuraOfShadows());
                DropItem(new Artifact_AxeOfTheHeavens());
                DropItem(new Artifact_AxeoftheMinotaur());
                DropItem(new Artifact_BeggarsRobe());
                DropItem(new Artifact_BelmontWhip());
                DropItem(new Artifact_BeltofHercules());
                DropItem(new Artifact_BladeDance());
                DropItem(new Artifact_BladeOfInsanity());
                DropItem(new Artifact_BladeOfTheRighteous());
                DropItem(new Artifact_BlazeOfDeath());
                DropItem(new Artifact_BlightGrippedLongbow());
                DropItem(new Artifact_BloodwoodSpirit());
                DropItem(new Artifact_BoneCrusher());
                DropItem(new Artifact_Bonesmasher());
                DropItem(new Artifact_BookOfKnowledge());
                DropItem(new Artifact_Boomstick());
                DropItem(new Artifact_BootsofHermes());
                DropItem(new Artifact_BootsofHydros());
                DropItem(new Artifact_BootsofLithos());
                DropItem(new Artifact_BootsofPyros());
                DropItem(new Artifact_BootsofStratos());
                DropItem(new Artifact_BowOfTheJukaKing());
                DropItem(new Artifact_BowofthePhoenix());
                DropItem(new Artifact_BraceletOfHealth());
                DropItem(new Artifact_BraceletOfTheElements());
                DropItem(new Artifact_BraceletOfTheVile());
                DropItem(new Artifact_BrambleCoat());
                DropItem(new Artifact_BraveKnightOfTheBritannia());
                DropItem(new Artifact_BreathOfTheDead());
                DropItem(new Artifact_BurglarsBandana());
                DropItem(new Artifact_Calm());
                DropItem(new Artifact_CandleCold());
                DropItem(new Artifact_CandleEnergy());
                DropItem(new Artifact_CandleFire());
                DropItem(new Artifact_CandleNecromancer());
                DropItem(new Artifact_CandlePoison());
                DropItem(new Artifact_CandleWizard());
                DropItem(new Artifact_CapOfFortune());
                DropItem(new Artifact_CapOfTheFallenKing());
                DropItem(new Artifact_CaptainJohnsHat());
                DropItem(new Artifact_CaptainQuacklebushsCutlass());
                DropItem(new Artifact_CavortingClub());
                DropItem(new Artifact_CircletOfTheSorceress());
                DropItem(new Artifact_CoifOfBane());
                DropItem(new Artifact_CoifOfFire());
                DropItem(new Artifact_ColdBlood());
                DropItem(new Artifact_ColdForgedBlade());
                DropItem(new Artifact_ConansHelm());
                DropItem(new Artifact_ConansLoinCloth());
                DropItem(new Artifact_ConansSword());
                DropItem(new Artifact_CrimsonCincture());
                DropItem(new Artifact_CrownOfTalKeesh());
                DropItem(new Artifact_DaggerOfVenom());
                DropItem(new Artifact_DarkGuardiansChest());
                DropItem(new Artifact_DarkLordsPitchfork());
                DropItem(new Artifact_DarkNeck());
                DropItem(new Artifact_DeathsMask());
                DropItem(new Artifact_DetectiveBoots());
                DropItem(new Artifact_DivineArms());
                DropItem(new Artifact_DivineCountenance());
                DropItem(new Artifact_DivineGloves());
                DropItem(new Artifact_DivineGorget());
                DropItem(new Artifact_DivineLeggings());
                DropItem(new Artifact_DivineTunic());
                DropItem(new Artifact_DjinnisRing());
                DropItem(new Artifact_DreadPirateHat());
                DropItem(new Artifact_DupresCollar());
                DropItem(new Artifact_DupresShield());
                DropItem(new Artifact_EarringsOfHealth());
                DropItem(new Artifact_EarringsOfTheElements());
                DropItem(new Artifact_EarringsOfTheMagician());
                DropItem(new Artifact_EarringsOfTheVile());
                DropItem(new Artifact_EmbroideredOakLeafCloak());
                DropItem(new Artifact_EnchantedTitanLegBone());
                DropItem(new Artifact_EssenceOfBattle());
                DropItem(new Artifact_EternalFlame());
                DropItem(new Artifact_EvilMageGloves());
                DropItem(new Artifact_Excalibur());
                DropItem(new Artifact_FalseGodsScepter());
                DropItem(new Artifact_FangOfRactus());
                DropItem(new Artifact_FesteringWound());
                DropItem(new Artifact_FeyLeggings());
                DropItem(new Artifact_FleshRipper());
                DropItem(new Artifact_Fortifiedarms());
                DropItem(new Artifact_FortunateBlades());
                DropItem(new Artifact_Frostbringer());
                DropItem(new Artifact_FurCapeOfTheSorceress());
                DropItem(new Artifact_Fury());
                DropItem(new Artifact_GandalfsHat());
                DropItem(new Artifact_GandalfsRobe());
                DropItem(new Artifact_GandalfsStaff());
                DropItem(new Artifact_GauntletsOfNobility());
                DropItem(new Artifact_GeishasObi());
                DropItem(new Artifact_GiantBlackjack());
                DropItem(new Artifact_GladiatorsCollar());
                DropItem(new Artifact_GlassSword());
                DropItem(new Artifact_GlovesOfAegis());
                DropItem(new Artifact_GlovesOfCorruption());
                DropItem(new Artifact_GlovesOfDexterity());
                DropItem(new Artifact_GlovesOfFortune());
                DropItem(new Artifact_GlovesOfInsight());
                DropItem(new Artifact_GlovesOfRegeneration());
                DropItem(new Artifact_GlovesOfTheFallenKing());
                DropItem(new Artifact_GlovesOfTheHarrower());
                DropItem(new Artifact_GlovesOfThePugilist());
                DropItem(new Artifact_GorgetOfAegis());
                DropItem(new Artifact_GorgetOfFortune());
                DropItem(new Artifact_GorgetOfInsight());
                DropItem(new Artifact_GrayMouserCloak());
                DropItem(new Artifact_GrimReapersLantern());
                DropItem(new Artifact_GrimReapersMask());
                DropItem(new Artifact_GrimReapersRobe());
                DropItem(new Artifact_GrimReapersScythe());
                DropItem(new Artifact_GuantletsOfAnger());
                DropItem(new Artifact_GwennosHarp());
                DropItem(new Artifact_HammerofThor());
                DropItem(new Artifact_HatOfTheMagi());
                DropItem(new Artifact_HeartOfTheLion());
                DropItem(new Artifact_HellForgedArms());
                DropItem(new Artifact_HelmOfAegis());
                DropItem(new Artifact_HelmOfBrilliance());
                DropItem(new Artifact_HelmOfInsight());
                DropItem(new Artifact_HelmOfSwiftness());
                DropItem(new Artifact_HolyKnightsArmPlates());
                DropItem(new Artifact_HolyKnightsBreastplate());
                DropItem(new Artifact_HolyKnightsGloves());
                DropItem(new Artifact_HolyKnightsGorget());
                DropItem(new Artifact_HolyKnightsLegging());
                DropItem(new Artifact_HolyKnightsPlateHelm());
                DropItem(new Artifact_HolySword());
                DropItem(new Artifact_HoodedShroudOfShadows());
                DropItem(new Artifact_HornOfKingTriton());
                DropItem(new Artifact_HuntersArms());
                DropItem(new Artifact_HuntersGloves());
                DropItem(new Artifact_HuntersGorget());
                DropItem(new Artifact_HuntersHeaddress());
                DropItem(new Artifact_HuntersLeggings());
                DropItem(new Artifact_HuntersTunic());
                DropItem(new Artifact_HydrosLexicon());
                DropItem(new Artifact_Indecency());
                DropItem(new Artifact_InquisitorsArms());
                DropItem(new Artifact_InquisitorsGorget());
                DropItem(new Artifact_InquisitorsHelm());
                DropItem(new Artifact_InquisitorsLeggings());
                DropItem(new Artifact_InquisitorsResolution());
                DropItem(new Artifact_InquisitorsTunic());
                DropItem(new Artifact_IolosLute());
                DropItem(new Artifact_IronwoodCrown());
                DropItem(new Artifact_JackalsArms());
                DropItem(new Artifact_JackalsCollar());
                DropItem(new Artifact_JackalsGloves());
                DropItem(new Artifact_JackalsHelm());
                DropItem(new Artifact_JackalsLeggings());
                DropItem(new Artifact_JackalsTunic());
                DropItem(new Artifact_JadeScimitar());
                DropItem(new Artifact_JesterHatofChuckles());
                DropItem(new Artifact_JinBaoriOfGoodFortune());
                DropItem(new Artifact_KamiNarisIndestructableDoubleAxe());
                DropItem(new Artifact_KodiakBearMask());
                DropItem(new Artifact_LegacyOfTheDreadLord());
                DropItem(new Artifact_LeggingsOfAegis());
                DropItem(new Artifact_LeggingsOfBane());
                DropItem(new Artifact_LeggingsOfDeceit());
                DropItem(new Artifact_LeggingsOfEmbers());
                DropItem(new Artifact_LeggingsOfEnlightenment());
                DropItem(new Artifact_LeggingsOfFire());
                DropItem(new Artifact_LegsOfFortune());
                DropItem(new Artifact_LegsOfInsight());
                DropItem(new Artifact_LegsOfNobility());
                DropItem(new Artifact_LegsOfTheFallenKing());
                DropItem(new Artifact_LegsOfTheHarrower());
                DropItem(new Artifact_LieutenantOfTheBritannianRoyalGuard());
                DropItem(new Artifact_LithosTome());
                DropItem(new Artifact_LongShot());
                DropItem(new Artifact_LuckyEarrings());
                DropItem(new Artifact_LuckyNecklace());
                DropItem(new Artifact_LuminousRuneBlade());
                DropItem(new Artifact_LunaLance());
                DropItem(new Artifact_MadmansHatchet());
                DropItem(new Artifact_MagesBand());
                DropItem(new Artifact_MagiciansIllusion());
                DropItem(new Artifact_MagiciansMempo());
                DropItem(new Artifact_MantleofHydros());
                DropItem(new Artifact_MantleofLithos());
                DropItem(new Artifact_MantleofPyros());
                DropItem(new Artifact_MantleofStratos());
                DropItem(new Artifact_MarbleShield());
                DropItem(new Artifact_MauloftheBeast());
                DropItem(new Artifact_MaulOfTheTitans());
                DropItem(new Artifact_MelisandesCorrodedHatchet());
                DropItem(new Artifact_MidnightBracers());
                DropItem(new Artifact_MidnightGloves());
                DropItem(new Artifact_MidnightHelm());
                DropItem(new Artifact_MidnightLegs());
                DropItem(new Artifact_MidnightTunic());
                DropItem(new Artifact_MinersPickaxe());
                DropItem(new Artifact_NightsKiss());
                DropItem(new Artifact_NordicVikingSword());
                DropItem(new Artifact_NoxBow());
                DropItem(new Artifact_NoxNightlight());
                DropItem(new Artifact_NoxRangersHeavyCrossbow());
                DropItem(new Artifact_OblivionsNeedle());
                DropItem(new Artifact_OrcChieftainHelm());
                DropItem(new Artifact_OrcishVisage());
                DropItem(new Artifact_OrnamentOfTheMagician());
                DropItem(new Artifact_OrnateCrownOfTheHarrower());
                DropItem(new Artifact_OssianGrimoire());
                DropItem(new Artifact_OverseerSunderedBlade());
                DropItem(new Artifact_Pacify());
                DropItem(new Artifact_PadsOfTheCuSidhe());
                DropItem(new Artifact_PendantOfTheMagi());
                DropItem(new Artifact_Pestilence());
                DropItem(new Artifact_PhantomStaff());
                DropItem(new Artifact_PixieSwatter());
                DropItem(new Artifact_PolarBearBoots());
                DropItem(new Artifact_PolarBearCape());
                DropItem(new Artifact_PolarBearMask());
                DropItem(new Artifact_PowerSurge());
                DropItem(new Artifact_PyrosGrimoire());
                DropItem(new Artifact_Quell());
                DropItem(new Artifact_QuiverOfBlight());
                DropItem(new Artifact_QuiverOfElements());
                DropItem(new Artifact_QuiverOfFire());
                DropItem(new Artifact_QuiverOfIce());
                DropItem(new Artifact_QuiverOfInfinity());
                DropItem(new Artifact_QuiverOfLightning());
                DropItem(new Artifact_QuiverOfRage());
                DropItem(new Artifact_RaedsGlory());
                DropItem(new Artifact_RamusNecromanticScalpel());
                DropItem(new Artifact_ResilientBracer());
                DropItem(new Artifact_Retort());
                DropItem(new Artifact_RighteousAnger());
                DropItem(new Artifact_RingOfHealth());
                DropItem(new Artifact_RingOfProtection());
                DropItem(new Artifact_RingOfTheElements());
                DropItem(new Artifact_RingOfTheMagician());
                DropItem(new Artifact_RingOfTheVile());
                DropItem(new Artifact_RobeofHydros());
                DropItem(new Artifact_RobeofLithos());
                DropItem(new Artifact_RobeofPyros());
                DropItem(new Artifact_RobeofStratos());
                DropItem(new Artifact_RobeOfTeleportation());
                DropItem(new Artifact_RobeOfTheEclipse());
                DropItem(new Artifact_RobeOfTheEquinox());
                DropItem(new Artifact_RobeOfTreason());
                DropItem(new Artifact_RobinHoodsBow());
                DropItem(new Artifact_RobinHoodsFeatheredHat());
                DropItem(new Artifact_RodOfResurrection());
                DropItem(new Artifact_RoyalArchersBow());
                DropItem(new Artifact_RoyalGuardsChestplate());
                DropItem(new Artifact_RoyalGuardsGorget());
                DropItem(new Artifact_RoyalGuardSurvivalKnife());
                DropItem(new Artifact_RuneCarvingKnife());
                DropItem(new Artifact_SamaritanRobe());
                DropItem(new Artifact_SamuraiHelm());
                DropItem(new Artifact_SerpentsFang());
                DropItem(new Artifact_ShadowBlade());
                DropItem(new Artifact_ShadowDancerArms());
                DropItem(new Artifact_ShadowDancerCap());
                DropItem(new Artifact_ShadowDancerGloves());
                DropItem(new Artifact_ShadowDancerGorget());
                DropItem(new Artifact_ShadowDancerLeggings());
                DropItem(new Artifact_ShadowDancerTunic());
                DropItem(new Artifact_ShaMontorrossbow());
                DropItem(new Artifact_ShardThrasher());
                DropItem(new Artifact_ShieldOfInvulnerability());
                DropItem(new Artifact_ShimmeringTalisman());
                DropItem(new Artifact_ShroudOfDeciet());
                DropItem(new Artifact_SilvanisFeywoodBow());
                DropItem(new Artifact_SinbadsSword());
                DropItem(new Artifact_SongWovenMantle());
                DropItem(new Artifact_SoulSeeker());
                DropItem(new Artifact_SpellWovenBritches());
                DropItem(new Artifact_SpiritOfTheTotem());
                DropItem(new Artifact_SprintersSandals());
                DropItem(new Artifact_StaffOfPower());
                DropItem(new Artifact_StaffofSnakes());
                DropItem(new Artifact_StaffOfTheMagi());
                DropItem(new Artifact_StitchersMittens());
                DropItem(new Artifact_Stormbringer());
                DropItem(new Artifact_StratosManual());
                DropItem(new Artifact_Subdue());
                DropItem(new Artifact_SwiftStrike());
                DropItem(new Artifact_TalonBite());
                DropItem(new Artifact_TheBeserkersMaul());
                DropItem(new Artifact_TheDragonSlayer());
                DropItem(new Artifact_TheDryadBow());
                DropItem(new Artifact_TheNightReaper());
                DropItem(new Artifact_TheRobeOfBritanniaAri());
                DropItem(new Artifact_TheTaskmaster());
                DropItem(new Artifact_TitansHammer());
                DropItem(new Artifact_TorchOfTrapFinding());
                DropItem(new Artifact_TotemArms());
                DropItem(new Artifact_TotemGloves());
                DropItem(new Artifact_TotemGorget());
                DropItem(new Artifact_TotemLeggings());
                DropItem(new Artifact_TotemOfVoid());
                DropItem(new Artifact_TotemTunic());
                DropItem(new Artifact_TownGuardsHalberd());
                DropItem(new Artifact_TunicOfAegis());
                DropItem(new Artifact_TunicOfBane());
                DropItem(new Artifact_TunicOfFire());
                DropItem(new Artifact_TunicOfTheFallenKing());
                DropItem(new Artifact_TunicOfTheHarrower());
                DropItem(new Artifact_VampiresRobe());
                DropItem(new Artifact_VampiricDaisho());
                DropItem(new Artifact_VioletCourage());
                DropItem(new Artifact_VoiceOfTheFallenKing());
                DropItem(new Artifact_WarriorsClasp());
                DropItem(new Artifact_WildfireBow());
                DropItem(new Artifact_Windsong());
                DropItem(new Artifact_WizardsPants());
                DropItem(new Artifact_WrathOfTheDryad());
                DropItem(new Artifact_YashimotosHatsuburi());
                DropItem(new Artifact_ZyronicClaw());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Artifacts(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(m_Opened);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            m_Opened = reader.ReadBool();
        }


    }
}