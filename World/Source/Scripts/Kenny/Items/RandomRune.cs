using System;

namespace Server.Items
{
    public enum OpenLocationType
    {
        // Towns
        IslesDread_Town_CimmeranHold = 0,
        Lodor_Town_Dusk = 1,
        Lodor_Town_Elidor = 2,
        Lodor_Town_GlacialHills = 3,
        Lodor_Town_Greensky = 4,
        Lodor_Town_Islegem = 5,
        Lodor_Town_KrakenReef = 6,
        Lodor_Town_Lodoria = 7,
        Lodor_Town_Portshine = 8,
        Lodor_Town_Springvale = 9,
        Lodor_Town_StarguidePort = 10,
        Lodor_Town_Whisper = 11,
        SavagedEmpire_Town_SavageSeaDocks = 12,
        SavagedEmpire_Town_VillageOfBarako = 13,
        SavagedEmpire_Town_VillageOfKurak = 14,
        Sosaria_Town_AnchorRock = 15,
        Sosaria_Town_Britain = 16,
        Sosaria_Town_Dawn = 17,
        Sosaria_Town_DeathGulch = 18,
        Sosaria_Town_DevilGuard = 19,
        Sosaria_Town_Fawn = 20,
        Sosaria_Town_GlacialCoast = 21,
        Sosaria_Town_Grey = 22,
        Sosaria_Town_IcecladFisherman = 23,
        Sosaria_Town_Montor = 24,
        Sosaria_Town_Moon = 25,
        Sosaria_Town_MountainCrest = 26,
        Sosaria_Town_Umbra = 27,
        Sosaria_Town_Yew = 28,
        Sosaria_Town_XardoksCastle = 29,
        Sosaria_Town_MountainStronghold = 30,
        Sosaria_Town_Renika = 31,

        // Dungeons - Isles of Dread
        IslesDread_Dungeon_AltarOfTheBloodGod = 32,
        IslesDread_Dungeon_BloodTemple = 33,
        IslesDread_Dungeon_GlacialScar = 34,
        IslesDread_Dungeon_IceQueenFortress = 35,
        IslesDread_Dungeon_SanctumOfSaltmarsh = 36,
        IslesDread_Dungeon_ScurvyReef = 37,
        IslesDread_Dungeon_TempleOfOsirus = 38,

        // Dungeons - Lodoria
        Lodor_Dungeon_CityOfEmbers = 39,
        Lodor_Dungeon_DungeonCovetous = 40,
        Lodor_Dungeon_DungeonDeceit = 41,
        Lodor_Dungeon_DungeonDespise = 42,
        Lodor_Dungeon_DungeonDestard = 43,
        Lodor_Dungeon_FrozenHells = 44,
        Lodor_Dungeon_DungeonHythloth = 45,
        Lodor_Dungeon_LizardmanCave = 46,
        Lodor_Dungeon_DungeonShame = 47,
        Lodor_Dungeon_TerathanKeep = 48,
        Lodor_Dungeon_VolcanicCaves = 49,
        Lodor_Dungeon_DungeonWrong = 50,

        // Dungeons - Savaged Empire
        SavagedEmpire_Dungeon_AncientWyrm = 51,
        SavagedEmpire_Dungeon_CastleOfTheMadArchmage = 52,
        SavagedEmpire_Dungeon_IsleOfTheLich = 53,
        SavagedEmpire_Dungeon_HallsOfOgrimar = 54,
        SavagedEmpire_Dungeon_RatmenMines = 55,
        SavagedEmpire_Dungeon_DungeonRock = 56,
        SavagedEmpire_Dungeon_TombOfKazibal = 57,
        SavagedEmpire_Dungeon_Tombs = 58,
        SavagedEmpire_Dungeon_StormGiantLair = 59,

        // Dungeons - Serpent Island
        SerpentIsland_Dungeon_AncientPrison = 60,
        SerpentIsland_Dungeon_CaveOfFire = 61,
        SerpentIsland_Dungeon_CaveOfSouls = 62,
        SerpentIsland_Dungeon_DungeonAnkh = 63,
        SerpentIsland_Dungeon_DungeonBane = 64,
        SerpentIsland_Dungeon_DungeonHate = 65,
        SerpentIsland_Dungeon_DungeonScorn = 66,
        SerpentIsland_Dungeon_DungeonTorment = 67,
        SerpentIsland_Dungeon_DungeonVile = 68,
        SerpentIsland_Dungeon_DungeonWicked = 69,
        SerpentIsland_Dungeon_DungeonWrath = 70,
        SerpentIsland_Dungeon_FloodedTemple = 71,
        SerpentIsland_Dungeon_GargoyleCrypts = 72,
        SerpentIsland_Dungeon_SerpentSanctum = 73,
        SerpentIsland_Dungeon_TombOfTheFallenWizard = 74,

        // Dungeons - Sosaria
        Sosaria_Dungeon_AccursedMaze = 75,
        Sosaria_Dungeon_AncientPyramid = 76,
        Sosaria_Dungeon_BlackBlade = 77,
        Sosaria_Dungeon_CastleExodus = 78,
        Sosaria_Dungeon_ChamberOfBane = 79,
        Sosaria_Dungeon_Clues = 80,
        Sosaria_Dungeon_ColdhallDepths = 81,
        Sosaria_Dungeon_DardinsPit = 82,
        Sosaria_Dungeon_DarkSanctum = 83,
        Sosaria_Dungeon_DarkTombs = 84,
        Sosaria_Dungeon_Doom = 85,
        Sosaria_Dungeon_FiresOfHell = 86,
        Sosaria_Dungeon_ForgottenHalls = 87,
        Sosaria_Dungeon_ForgottenTombs = 88,
        Sosaria_Dungeon_FrozenDungeon1 = 89,
        Sosaria_Dungeon_FrozenDungeon2 = 90,
        Sosaria_Dungeon_FrozenDungeon3 = 91,
        Sosaria_Dungeon_FrozenDungeon4 = 92,
        Sosaria_Dungeon_FrozenDungeon5 = 93,
        Sosaria_Dungeon_FrozenDungeon6 = 94,
        Sosaria_Dungeon_FrozenDungeon7 = 95,
        Sosaria_Dungeon_MagmaVaults = 96,
        Sosaria_Dungeon_MinesOfMorinia = 97,
        Sosaria_Dungeon_MontorSewers = 98,
        Sosaria_Dungeon_PerinianDepths = 99,
        Sosaria_Dungeon_ShroudedGrave = 100,
        Sosaria_Dungeon_TimeAwaits = 101,

        // Dungeons - Umber Veil
        UmberVeil_Dungeon_Mausoleum = 102,
        UmberVeil_Dungeon_TowerOfBrass = 103,

        // Others
        IslesDread_Other_CimmeranMines = 104,
        Lodor_Other_RiverfrontShipBuilders = 105,
        SavagedEmpire_Other_BarakoMines = 106,
        SavagedEmpire_Other_Cemetery = 107,
        SavagedEmpire_Other_DesertMansion = 108,
        SavagedEmpire_Other_DrakeIsle = 109,
        SavagedEmpire_Other_DrakePeninsula = 110,
        SavagedEmpire_Other_GoldenAlchemist = 111,
        SavagedEmpire_Other_HedgeMaze = 112,
        SavagedEmpire_Other_OrcFort = 113,
        SavagedEmpire_Other_PixieCave = 114,
        SerpentIsland_Other_BurningMines = 115,
        SerpentIsland_Other_SerpentSailDocks = 116,
        Sosaria_Other_AbandonedHome1 = 117,
        Sosaria_Other_AbandonedHome2 = 118,
        Sosaria_Other_AncientTemple = 119,
        Sosaria_Other_BrigandFort = 120,
        Sosaria_Other_DarkFortress = 121,
        Sosaria_Other_LichTower = 122,
        Sosaria_Other_LightHouse = 123,
        Sosaria_Other_MangarsTower = 124,
        Sosaria_Other_LargeOrcFort = 125,
        Sosaria_Other_SmalOrcFort = 126,
        Sosaria_Other_RatmenFort = 127,
        Sosaria_Other_RatmenRuins = 128,
        Sosaria_Other_SmallRuins = 129,
        Sosaria_Other_SwampRuinsOfTheDead = 130,
        Sosaria_Other_UnderworldGate = 131,
        Sosaria_Other_AncientGraveyard = 132,
        Sosaria_Other_ShimazuDojo = 133,
        Sosaria_Other_WesternRuins = 134
    }

    public class RandomRune : RecallRune
    {
        [Constructable]
        public RandomRune() : base()
        {
            
             if (Utility.RandomMinMax(1, 100) > 60)
             {
                InitBaseProps();
                ApplyLocationType(OpenLocationType.Sosaria_Town_Britain);
             } else
             {
                RandomTownType();
              }
          
        }

        [Constructable]
        public RandomRune(OpenLocationType type) : base()
        {
            InitBaseProps();
            ApplyLocationType(type);
        }

        private void RandomTownType()
        {
            InitBaseProps();
            var values = (OpenLocationType[])Enum.GetValues(typeof(OpenLocationType));
            ApplyLocationType(values[Utility.Random(values.Length)]);
        }

        private void InitBaseProps()
        {
            Marked = true;
        }

        private void ApplyLocationType(OpenLocationType type)
        {
            switch (type)
            {
                // Towns
                case OpenLocationType.IslesDread_Town_CimmeranHold:
                    Description = "Cimmeran Hold (Isles Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(358, 1123, 15);
                    break;

                case OpenLocationType.Lodor_Town_Dusk:
                    Description = "Dusk (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2650, 3181, 0);
                    break;

                case OpenLocationType.Lodor_Town_Elidor:
                    Description = "Elidor (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2930, 1327, 0);
                    break;

                case OpenLocationType.Lodor_Town_GlacialHills:
                    Description = "Glacial Hills (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(3667, 391, 0);
                    break;

                case OpenLocationType.Lodor_Town_Greensky:
                    Description = "Greensky (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(4222, 2996, 0);
                    break;

                case OpenLocationType.Lodor_Town_Islegem:
                    Description = "Islegem (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2812, 2265, 0);
                    break;

                case OpenLocationType.Lodor_Town_KrakenReef:
                    Description = "Kraken Reef (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(4800, 3279, 31);
                    break;

                case OpenLocationType.Lodor_Town_Lodoria:
                    Description = "Lodoria (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(1912, 2187, 0);
                    break;

                case OpenLocationType.Lodor_Town_Portshine:
                    Description = "Portshine (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(845, 2026, 0);
                    break;

                case OpenLocationType.Lodor_Town_Springvale:
                    Description = "Springvale (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(4223, 1459, 0);
                    break;

                case OpenLocationType.Lodor_Town_StarguidePort:
                    Description = "Starguide Port (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2335, 3160, 0);
                    break;

                case OpenLocationType.Lodor_Town_Whisper:
                    Description = "Whisper (Lodor)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(924, 948, 0);
                    break;

                case OpenLocationType.SavagedEmpire_Town_SavageSeaDocks:
                    Description = "Savage Sea Docks (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1088, 316, 66);
                    break;

                case OpenLocationType.SavagedEmpire_Town_VillageOfBarako:
                    Description = "Village of Barako (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(285, 1698, 37);
                    break;

                case OpenLocationType.SavagedEmpire_Town_VillageOfKurak:
                    Description = "Village of Kurak (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(728, 921, -2);
                    break;

                case OpenLocationType.Sosaria_Town_AnchorRock:
                    Description = "Anchor Rock (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(367, 1421, 66);
                    break;

                case OpenLocationType.Sosaria_Town_Britain:
                    Description = "Britain (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2999, 1044, 0);
                    break;

                case OpenLocationType.Sosaria_Town_Dawn:
                    Description = "Dawn (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(5919, 2881, 0);
                    break;

                case OpenLocationType.Sosaria_Town_DeathGulch:
                    Description = "Death Gulch (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3717, 1540, 0);
                    break;

                case OpenLocationType.Sosaria_Town_DevilGuard:
                    Description = "Devil Guard (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1656, 1484, 2);
                    break;

                case OpenLocationType.Sosaria_Town_Fawn:
                    Description = "Fawn (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2119, 276, 0);
                    break;

                case OpenLocationType.Sosaria_Town_GlacialCoast:
                    Description = "Glacial Coast (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4766, 1196, 2);
                    break;

                case OpenLocationType.Sosaria_Town_Grey:
                    Description = "Grey (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(902, 2063, 0);
                    break;

                case OpenLocationType.Sosaria_Town_IcecladFisherman:
                    Description = "Iceclad Fisherman (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4326, 1169, 2);
                    break;

                case OpenLocationType.Sosaria_Town_Montor:
                    Description = "Montor (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3212, 2610, 1);
                    break;

                case OpenLocationType.Sosaria_Town_Moon:
                    Description = "Moon (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(806, 728, 0);
                    break;

                case OpenLocationType.Sosaria_Town_MountainCrest:
                    Description = "Mountain Crest (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4514, 1276, 2);
                    break;

                case OpenLocationType.Sosaria_Town_Umbra:
                    Description = "Umbra (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2662, 3272, 0);
                    break;

                case OpenLocationType.Sosaria_Town_Yew:
                    Description = "Yew (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2433, 876, 2);
                    break;

                case OpenLocationType.Sosaria_Town_XardoksCastle:
                    Description = "Xardok's Castle";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4478, 1837, 0);
                    break;

                case OpenLocationType.Sosaria_Town_MountainStronghold:
                    Description = "Mountain Stronghold (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1405, 3691, 45);
                    break;

                case OpenLocationType.Sosaria_Town_Renika:
                    Description = "Renika (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1449, 3787, 0);
                    break;

                // Dungeons - Isles of Dread
                case OpenLocationType.IslesDread_Dungeon_AltarOfTheBloodGod:
                    Description = "Altar of the Blood God (Challenging) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(1131, 1031, 30);
                    break;

                case OpenLocationType.IslesDread_Dungeon_BloodTemple:
                    Description = "Blood Temple (Challenging) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(1260, 1233, 0);
                    break;

                case OpenLocationType.IslesDread_Dungeon_GlacialScar:
                    Description = "Glacial Scar (Challenging) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(212, 178, 45);
                    break;

                case OpenLocationType.IslesDread_Dungeon_IceQueenFortress:
                    Description = "Ice Queen Fortress (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(318, 327, 5);
                    break;

                case OpenLocationType.IslesDread_Dungeon_SanctumOfSaltmarsh:
                    Description = "Sanctum of Saltmarsh (Hard) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(926, 874, 0);
                    break;

                case OpenLocationType.IslesDread_Dungeon_ScurvyReef:
                    Description = "Scurvy Reef (Challenging) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(713, 493, 1);
                    break;

                case OpenLocationType.IslesDread_Dungeon_TempleOfOsirus:
                    Description = "Temple of Osirus (Challenging) (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(602, 819, 20);
                    break;

                // Dungeons - Lodoria
                case OpenLocationType.Lodor_Dungeon_CityOfEmbers:
                    Description = "City of Embers (Normal) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(3196, 3316, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonCovetous:
                    Description = "Dungeon Covetous (Challenging) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(4021, 2436, 2);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonDeceit:
                    Description = "Dungeon Deceit (Hard) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2524, 755, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonDespise:
                    Description = "Dungeon Despise (Challenging) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(1278, 1851, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonDestard:
                    Description = "Dungeon Destard (Challenging) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(750, 629, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_FrozenHells:
                    Description = "Frozen Hells (Difficult) (Lodoria)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(227, 30, 30);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonHythloth:
                    Description = "Dungeon Hythloth (Normal) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(1634, 2805, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_LizardmanCave:
                    Description = "Lizardman Cave (Difficult) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(960, 2669, 5);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonShame:
                    Description = "Dungeon Shame (Difficult) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(5421, 3154, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_TerathanKeep:
                    Description = "Terathan Keep (Difficult) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(627, 2395, 2);
                    break;

                case OpenLocationType.Lodor_Dungeon_VolcanicCaves:
                    Description = "Volcanic Caves (Normal) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(3105, 3597, 0);
                    break;

                case OpenLocationType.Lodor_Dungeon_DungeonWrong:
                    Description = "Dungeon Wrong (Difficult) (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2252, 853, 0);
                    break;

                // Dungeons - Savaged Empire
                case OpenLocationType.SavagedEmpire_Dungeon_AncientWyrm:
                    Description = "Ancient Wyrm (Challenging) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(779, 612, 15);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_CastleOfTheMadArchmage:
                    Description = "Castle of the Mad Archmage (Hard) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(464, 851, -60);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_IsleOfTheLich:
                    Description = "Isle of the Lich (Hard) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1051, 459, 16);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_HallsOfOgrimar:
                    Description = "Halls of Ogrimar (Deadly) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1107, 1380, 17);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_RatmenMines:
                    Description = "Ratmen Mines (Challenging) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(158, 1369, 32);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_DungeonRock:
                    Description = "Dungeon Rock (Hard) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1092, 1038, 0);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_TombOfKazibal:
                    Description = "Tomb of Kazibal (Hard) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(368, 298, 57);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_Tombs:
                    Description = "Tombs (Deadly) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(687, 94, 56);
                    break;

                case OpenLocationType.SavagedEmpire_Dungeon_StormGiantLair:
                    Description = "Storm Giant Lair (Deadly) (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(283, 466, 14);
                    break;

                // Dungeons - Serpent Island
                case OpenLocationType.SerpentIsland_Dungeon_AncientPrison:
                    Description = "Ancient Prison (Normal) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(748, 846, 1);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_CaveOfFire:
                    Description = "Cave of Fire (Difficult) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(561, 1143, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_CaveOfSouls:
                    Description = "Cave of Souls (Challenging) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(121, 1475, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonAnkh:
                    Description = "Dungeon Ankh (Hard) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(465, 1435, 2);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonBane:
                    Description = "Dungeon Bane (Normal) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(310, 760, 2);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonHate:
                    Description = "Dungeon Hate (Difficult) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1457, 1220, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonScorn:
                    Description = "Dungeon Scorn (Challenging) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1463, 873, 2);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonTorment:
                    Description = "Dungeon Torment (Hard) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1689, 1224, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonVile:
                    Description = "Dungeon Vile (Normal) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1554, 991, 2);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonWicked:
                    Description = "Dungeon Wicked (Difficult) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(733, 260, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_DungeonWrath:
                    Description = "Dungeon Wrath (Challenging) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1803, 918, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_FloodedTemple:
                    Description = "Flooded Temple (Hard) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1069, 953, 2);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_GargoyleCrypts:
                    Description = "Gargoyle Crypts (Normal) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1267, 936, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_SerpentSanctum:
                    Description = "Serpent Sanctum (Difficult) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1092, 1610, 0);
                    break;

                case OpenLocationType.SerpentIsland_Dungeon_TombOfTheFallenWizard:
                    Description = "Tomb of the Fallen Wizard (Difficult) (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(1056, 1338, 0);
                    break;

                // Dungeons - Sosaria
                case OpenLocationType.Sosaria_Dungeon_AccursedMaze:
                    Description = "Accursed Maze (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(878, 594, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_AncientPyramid:
                    Description = "Ancient Pyramid (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1170, 471, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_BlackBlade:
                    Description = "Black Blade (Challenging) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4505, 1894, 2);
                    break;

                case OpenLocationType.Sosaria_Dungeon_CastleExodus:
                    Description = "Castle Exodus (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(876, 2703, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_ChamberOfBane:
                    Description = "Chamber of Bane (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1427, 1555, 2);
                    break;

                case OpenLocationType.Sosaria_Dungeon_Clues:
                    Description = "Clues (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3760, 2041, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_ColdhallDepths:
                    Description = "Coldhall Depths (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4695, 1296, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_DardinsPit:
                    Description = "Dardin's Pit (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3006, 448, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_DarkSanctum:
                    Description = "Dark Sanctum (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3187, 2500, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_DarkTombs:
                    Description = "Dark Tombs (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2659, 3309, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_Doom:
                    Description = "Doom (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1628, 2561, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FiresOfHell:
                    Description = "Fires of Hell (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3345, 1650, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_ForgottenHalls:
                    Description = "Forgotten Halls (Challenging) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3015, 944, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_ForgottenTombs:
                    Description = "Forgotten Tombs (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3069, 965, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon1:
                    Description = "Frozen Dungeon 1 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4397, 1264, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon2:
                    Description = "Frozen Dungeon 2 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4460, 1218, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon3:
                    Description = "Frozen Dungeon 3 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4459, 1266, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon4:
                    Description = "Frozen Dungeon 4 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4628, 1351, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon5:
                    Description = "Frozen Dungeon 5 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4702, 1209, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon6:
                    Description = "Frozen Dungeon 6 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(4809, 1276, 5);
                    break;

                case OpenLocationType.Sosaria_Dungeon_FrozenDungeon7:
                    Description = "Frozen Dungeon 7 (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(5049, 1220, 30);
                    break;

                case OpenLocationType.Sosaria_Dungeon_MagmaVaults:
                    Description = "Magma Vaults (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2366, 932, 2);
                    break;

                case OpenLocationType.Sosaria_Dungeon_MinesOfMorinia:
                    Description = "Mines of Morinia (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1022, 1372, 2);
                    break;

                case OpenLocationType.Sosaria_Dungeon_MontorSewers:
                    Description = "Montor Sewers (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3058, 2562, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_PerinianDepths:
                    Description = "Perinian Depths (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3619, 460, 0);
                    break;

                case OpenLocationType.Sosaria_Dungeon_ShroudedGrave:
                    Description = "Shrouded Grave (Easy) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(933, 1978, 20);
                    break;

                case OpenLocationType.Sosaria_Dungeon_TimeAwaits:
                    Description = "Time Awaits (Normal) (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3831, 1494, 0);
                    break;

                // Dungeons - Umber Veil
                case OpenLocationType.UmberVeil_Dungeon_Mausoleum:
                    Description = "Mausoleum (Difficult) (Umber Veil)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1531, 3599, 0);
                    break;

                case OpenLocationType.UmberVeil_Dungeon_TowerOfBrass:
                    Description = "Tower of Brass (Difficult) (Umber Veil)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1593, 3376, 15);
                    break;

                // Others
                case OpenLocationType.IslesDread_Other_CimmeranMines:
                    Description = "Cimmeran Mines (Isles of Dread)";
                    TargetMap = Map.IslesDread;
                    Target = new Point3D(1229, 187, 0);
                    break;

                case OpenLocationType.Lodor_Other_RiverfrontShipBuilders:
                    Description = "Riverfront Ship Builders (Lodoria)";
                    TargetMap = Map.Lodor;
                    Target = new Point3D(2173, 2779, 0);
                    break;

                case OpenLocationType.SavagedEmpire_Other_BarakoMines:
                    Description = "Barako Mines (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1122, 2536, -1);
                    break;

                case OpenLocationType.SavagedEmpire_Other_Cemetery:
                    Description = "Cemetery (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(262, 1385, 2);
                    break;

                case OpenLocationType.SavagedEmpire_Other_DesertMansion:
                    Description = "Desert Mansion (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(789, 351, 41);
                    break;

                case OpenLocationType.SavagedEmpire_Other_DrakeIsle:
                    Description = "Drake Isle (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(879, 172, 45);
                    break;

                case OpenLocationType.SavagedEmpire_Other_DrakePeninsula:
                    Description = "Drake Peninsula (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(180, 311, 6);
                    break;

                case OpenLocationType.SavagedEmpire_Other_GoldenAlchemist:
                    Description = "Golden Alchemist (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(1103, 1941, -28);
                    break;

                case OpenLocationType.SavagedEmpire_Other_HedgeMaze:
                    Description = "Hedge Maze (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(926, 1777, 26);
                    break;

                case OpenLocationType.SavagedEmpire_Other_OrcFort:
                    Description = "Orc Fort (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(200, 1333, 0);
                    break;

                case OpenLocationType.SavagedEmpire_Other_PixieCave:
                    Description = "Pixie Cave (Savaged Empire)";
                    TargetMap = Map.SavagedEmpire;
                    Target = new Point3D(147, 849, 98);
                    break;

                case OpenLocationType.SerpentIsland_Other_BurningMines:
                    Description = "Burning Mines (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(2197, 1681, 21);
                    break;

                case OpenLocationType.SerpentIsland_Other_SerpentSailDocks:
                    Description = "Serpent Sail Docks (Serpent Island)";
                    TargetMap = Map.SerpentIsland;
                    Target = new Point3D(912, 1819, 21);
                    break;

                case OpenLocationType.Sosaria_Other_AbandonedHome1:
                    Description = "Abandoned Home 1 (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1914, 919, 25);
                    break;

                case OpenLocationType.Sosaria_Other_AbandonedHome2:
                    Description = "Abandoned Home 2 (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3329, 2063, 40);
                    break;

                case OpenLocationType.Sosaria_Other_AncientTemple:
                    Description = "Ancient Temple (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3696, 533, 5);
                    break;

                case OpenLocationType.Sosaria_Other_BrigandFort:
                    Description = "Brigand Fort (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2975, 372, 0);
                    break;

                case OpenLocationType.Sosaria_Other_DarkFortress:
                    Description = "Dark Fortress (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3823, 1874, 2);
                    break;

                case OpenLocationType.Sosaria_Other_LichTower:
                    Description = "Lich Tower (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3529, 2292, 0);
                    break;

                case OpenLocationType.Sosaria_Other_LightHouse:
                    Description = "Light House (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3196, 524, 0);
                    break;

                case OpenLocationType.Sosaria_Other_MangarsTower:
                    Description = "Mangar's Tower (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2824, 1901, 0);
                    break;

                case OpenLocationType.Sosaria_Other_LargeOrcFort:
                    Description = "Large Orc Fort (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(2311, 1844, 0);
                    break;

                case OpenLocationType.Sosaria_Other_SmalOrcFort:
                    Description = "Smal Orc Fort (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(573, 517, 0);
                    break;

                case OpenLocationType.Sosaria_Other_RatmenFort:
                    Description = "Ratmen Fort (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(3423, 1187, 0);
                    break;

                case OpenLocationType.Sosaria_Other_RatmenRuins:
                    Description = "Ratmen Ruins (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1290, 1472, 0);
                    break;

                case OpenLocationType.Sosaria_Other_SmallRuins:
                    Description = "Small Ruins (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1715, 1813, 0);
                    break;

                case OpenLocationType.Sosaria_Other_SwampRuinsOfTheDead:
                    Description = "Swamp Ruins of the Dead (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(544, 214, 0);
                    break;

                case OpenLocationType.Sosaria_Other_UnderworldGate:
                    Description = "Underworld Gate (Sosaria)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1445, 1629, 0);
                    break;

                case OpenLocationType.Sosaria_Other_AncientGraveyard:
                    Description = "Ancient Graveyard (Umber Veil)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1842, 3300, 2);
                    break;

                case OpenLocationType.Sosaria_Other_ShimazuDojo:
                    Description = "Shimazu Dojo (Umber Veil)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1327, 3601, 45);
                    break;

                case OpenLocationType.Sosaria_Other_WesternRuins:
                    Description = "Western Ruins (Umber Veil)";
                    TargetMap = Map.Sosaria;
                    Target = new Point3D(1103, 3362, 12);
                    break;

                default:
                    ApplyLocationType(OpenLocationType.Sosaria_Town_Britain);
                    break;
            }
        }

        public RandomRune(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)1); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
