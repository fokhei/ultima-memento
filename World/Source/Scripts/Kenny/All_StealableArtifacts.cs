using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_StealableArtifacts : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_StealableArtifacts()
        {
            m_Opened = false;
            Name = "Stealable Artifacts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                // TODO: fix random graphicId
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new BagOfHolding());
                DropItem(new BambooScreen());
                DropItem(new BedOfNailsDeed());
                DropItem(new BloodyPentagramDeed());
                DropItem(new BlueSoulstone());
                DropItem(new BoneCouchDeed());
                DropItem(new BoneTableDeed());
                DropItem(new BoneThroneDeed());
                DropItem(new BrokenChair());
                DropItem(new CandelabraOfSouls());
                DropItem(new Cards());
                DropItem(new Cards2());
                DropItem(new Cards3());
                DropItem(new Cards4());
                DropItem(new ColoringBook());
                DropItem(new CreepyPortraitDeed());
                DropItem(new CrossbowBolts());
                DropItem(new DecoArrowShafts());
                DropItem(new DecoBlackmoor());
                DropItem(new DecoBloodspawn());
                DropItem(new DecoBrimstone());
                DropItem(new DecoCards5());
                DropItem(new DecoCrystalBall());
                DropItem(new DecoDeckOfTarot());
                DropItem(new DecoDeckOfTarot2());
                DropItem(new DecoDragonsBlood());
                DropItem(new DecoDragonsBlood2());
                DropItem(new DecoEyeOfNewt());
                DropItem(new DecoFlower());
                DropItem(new DecoFlower2());
                DropItem(new DecoFullJar());
                DropItem(new DecoGarlic());
                DropItem(new DecoGarlic2());
                DropItem(new DecoGarlicBulb());
                DropItem(new DecoGarlicBulb2());
                DropItem(new DecoGinseng());
                DropItem(new DecoGinseng2());
                DropItem(new DecoGinsengRoot());
                DropItem(new DecoGinsengRoot2());
                DropItem(new DecoMagicalCrystal());
                DropItem(new DecoMandrake());
                DropItem(new DecoMandrake2());
                DropItem(new DecoMandrake3());
                DropItem(new DecoMandrakeRoot());
                DropItem(new DecoMandrakeRoot2());
                DropItem(new DecoNightshade());
                DropItem(new DecoNightshade2());
                DropItem(new DecoNightshade3());
                DropItem(new DecoObsidian());
                DropItem(new DecoPumice());
                DropItem(new DecoRock());
                DropItem(new DecoRock2());
                DropItem(new DecoRocks());
                DropItem(new DecoRocks2());
                DropItem(new DecoRoseOfTrinsic());
                DropItem(new DecoRoseOfTrinsic2());
                DropItem(new DecoRoseOfTrinsic3());
                DropItem(new DecoSpittoon());
                DropItem(new DecoStatueDeed());
                DropItem(new DecoTarot());
                DropItem(new DecoTarot2());
                DropItem(new DecoTarot3());
                DropItem(new DecoTarot4());
                DropItem(new DecoTarot5());
                DropItem(new DecoTarot6());
                DropItem(new DecoTarot7());
                DropItem(new DecoWyrmsHeart());
                DropItem(new Dice10());
                DropItem(new Dice12());
                DropItem(new Dice20());
                DropItem(new Dice4());
                DropItem(new Dice6());
                DropItem(new Dice8());
                DropItem(new DirtPatch());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DragonOrbStatue());
                DropItem(new DruidMirror());
                DropItem(new DungeonMastersGuide());
                DropItem(new EmptyJar());
                DropItem(new EmptyToolKit());
                DropItem(new EmptyToolKit2());
                DropItem(new EverlastingBottle());
                DropItem(new EverlastingLoaf());
                DropItem(new EvilIdolSkull());
                DropItem(new EvilItems());
                DropItem(new FancyWindChimes());
                DropItem(new FireHorn());
                DropItem(new FlamingHeadDeed());
                DropItem(new GemOfSeeing());
                DropItem(new GoldBricks());
                DropItem(new GrizzledMareStatuette());
                DropItem(new GuillotineDeed());
                DropItem(new GygaxStatue());
                DropItem(new HalfEmptyJar());
                DropItem(new HangingSkeletonDeed());
                DropItem(new HaunterMirrorDeed());
                DropItem(new HorseArmor());
                DropItem(new IronMaidenDeed());
                DropItem(new JokeBook());
                DropItem(new LargeBagofHolding());
                DropItem(new Lockpicks());
                DropItem(new LuckyHorseShoes());
                DropItem(new MediumBagofHolding());
                DropItem(new MonsterManual());
                DropItem(new MonsterStatueDeed());
                DropItem(new MountedPixieBlueDeed());
                DropItem(new MountedPixieGreenDeed());
                DropItem(new MountedPixieLimeDeed());
                DropItem(new MountedPixieOrangeDeed());
                DropItem(new MountedPixieWhiteDeed());
                DropItem(new OrientalItems());
                DropItem(new OrientBasket1());
                DropItem(new OrientBasket2());
                DropItem(new OrientBasket3());
                DropItem(new OrientBasket4());
                DropItem(new OrientBasket5());
                DropItem(new OrigamiPaper());
                DropItem(new PandorasBox());
                DropItem(new PaperLantern());
                DropItem(new PhillipsWoodenSteed());
                DropItem(new PlayersHandbook());
                DropItem(new PlayingCards());
                DropItem(new PlayingCards2());
                DropItem(new RedHangingLantern());
                DropItem(new RedSoulstone());
                DropItem(new RewardBrazierDeed());
                DropItem(new RoundPaperLantern());
                DropItem(new SackOfHolding());
                DropItem(new SacrificialAltarDeed());
                DropItem(new ShojiLantern());
                DropItem(new ShojiScreen());
                DropItem(new SkullPole());
                DropItem(new SlayerDeed());
                DropItem(new SmallBagofHolding());
                DropItem(new SoulStone());
                DropItem(new SpecialJars());
                DropItem(new StoneStatueDeed());
                DropItem(new SuitOfGoldArmorDeed());
                DropItem(new SuitOfSilverArmorDeed());
                DropItem(new ToolKit());
                DropItem(new TormentedChains());
                DropItem(new TowerLantern());
                DropItem(new UnfinishedBarrel());
                DropItem(new UnsettlingPortraitDeed());
                DropItem(new WallBlood());
                DropItem(new WeaponEngravingTool());
                DropItem(new WhiteHangingLantern());
                DropItem(new WindChimes());
                DropItem(new WindSpirit());
                DropItem(new WizardsStatue());
                DropItem(new WoodenCoffinDeed());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_StealableArtifacts(Serial serial) : base(serial)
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