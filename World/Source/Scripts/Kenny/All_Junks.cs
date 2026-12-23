using System;
using Server;
using Server.Engines.Mahjong;
using Server.Items;

namespace Server.Items
{
    public class All_Junks : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Junks()
        {
            m_Opened = false;
            Name = "Junks";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 10;
               
                
                DropItem(new AlternateRealityMap());
                
                DropItem(new ArtifactManual());
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new Axle());
                DropItem(new AxleGears());
                
                DropItem(new BarrelHoops());
                DropItem(new BarrelLid());
                DropItem(new BarrelStaves());
                DropItem(new BarrelTap());
                DropItem(new Beeswax());
                DropItem(new BlackCatStatue());
                DropItem(new BlueSoulstone());
                DropItem(new Bone());
               
                
             
                DropItem(new BurningScarecrowA());
                DropItem(new Cards());
                DropItem(new Cards2());
                DropItem(new Cards3());
                DropItem(new Cards4());
                DropItem(new CarpetBuild());
                DropItem(new CeramicMug());
                DropItem(new ClockParts());
               
                DropItem(new ConsecratedBowString());
                DropItem(new ConsecratedSharpeningStone());
                DropItem(new ConsecratedWeightingStone());
                DropItem(new CopperWire());
                DropItem(new Cotton{ Amount = amount });
                DropItem(new CreepyPortraitDeed());
                DropItem(new CrossbowBolts());
                DropItem(new CrystallineJar());
                DropItem(new DaemonDartBoardEastDeed());
                DropItem(new DecoArrowShafts());
                DropItem(new DecoBlackmoor());
                DropItem(new DecoBloodspawn());
                DropItem(new DecoBrimstone());
                DropItem(new DecoCards5());
                DropItem(new DecoCrystalBall());
                DropItem(new DecoDragonsBlood());
                DropItem(new DecoDragonsBlood2());
                DropItem(new DecoEyeOfNewt());
                DropItem(new DecoFullJar());
                DropItem(new DecoMagicalCrystal());
                DropItem(new DecoObsidian());
                DropItem(new DecoPumice());
                DropItem(new DecoSpittoon());
                DropItem(new DecoStatueDeed());
                DropItem(new DecoWyrmsHeart());
                DropItem(new DenseBowString());
                DropItem(new DenseSharpeningStone());
                DropItem(new DenseWeightingStone());
                DropItem(new DirtPatch());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DockingLantern());
                DropItem(new DragonOrbStatue());
                DropItem(new DruidMirror());
                DropItem(new DungeonMastersGuide());
              
                DropItem(new ElementalBowString());
                DropItem(new ElementalSharpeningStone());
                DropItem(new ElementalWeightingStone());
                DropItem(new EmptyJar());
                DropItem(new EmptyToolKit());
                DropItem(new EmptyToolKit2());
                DropItem(new EverlastingBottle());
                DropItem(new EverlastingLoaf());
              
               
                DropItem(new FireHorn());
                DropItem(new Flax{ Amount = amount });
                DropItem(new Fork());
                DropItem(new ForkLeft());
                DropItem(new ForkRight());
                DropItem(new Gears());
                DropItem(new GemOfSeeing());
                DropItem(new GlassMug());
                DropItem(new Goblet());
                DropItem(new GoldBricks());
                DropItem(new GoldWire());
                DropItem(new HalfEmptyJar());
                DropItem(new halloween_block_eastAddonDeed());
                
             
                DropItem(new halloween_shackles());
                DropItem(new HalloweenBag());
                DropItem(new HalloweenPylonFire());
                DropItem(new HeavyBowString());
                DropItem(new HeavySharpeningStone());
                DropItem(new HeavyWeightingStone());
                DropItem(new HenchmanArcherItem());
                DropItem(new HenchmanFighterItem());
                DropItem(new HenchmanMonsterItem());
                DropItem(new HenchmanWizardItem());
                DropItem(new Hinge());
                DropItem(new HorseArmor());
                DropItem(new IronWire());
                DropItem(new Knife());
                DropItem(new KnifeLeft());
                DropItem(new KnifeRight());
                DropItem(new LuckyHorseShoes());
                DropItem(new MagicalWand());
                DropItem(new MagicSkeltonsKey());
                DropItem(new MalletStake());
                DropItem(new MasterSkeletonsKey());
                DropItem(new MonsterManual());
                DropItem(new MonsterStatueDeed());
                DropItem(new MoonStone());
               
                DropItem(new MountingBase());
                DropItem(new MyCircusTentEastAddonDeed());
                DropItem(new MyTentSouthAddonDeed());
                
                DropItem(new OilCloth());
                DropItem(new OrientalItems());
                DropItem(new OrigamiPaper());
                DropItem(new PaintCanvas());
                DropItem(new PaintsAndBrush());
                DropItem(new PandorasBox());
                DropItem(new PewterMug());
                DropItem(new PhillipsWoodenSteed());
                DropItem(new Pillows());
                DropItem(new Plate());
                DropItem(new PlayersHandbook());
                DropItem(new PlayingCards());
                DropItem(new PlayingCards2());
                DropItem(new PowderOfTemperament());
                DropItem(new PowerScroll(SkillName.Alchemy, 105));
                
                DropItem(new RecallRune());
                DropItem(new RedSoulstone());
             
                DropItem(new Rope());
                DropItem(new RoseEastLargeAddonDeed());
                DropItem(new RoseEastSmallAddonDeed());
                DropItem(new RoseSouthLargeAddonDeed());
                DropItem(new RoseSouthSmallAddonDeed());
                DropItem(new RoughBowString());
                DropItem(new RoughSharpeningStone());
                DropItem(new RoughWeightingStone());
                DropItem(new Runebook());
                DropItem(new RustyJunk());
                DropItem(new Scales());
            
                DropItem(new ScrollofTranscendence(SkillName.Alchemy, 0.1));
                DropItem(new SextantParts());
               
                DropItem(new SilverWire());
                DropItem(new SkeletonsKey());
                DropItem(new SkullMug());
                DropItem(new SlaversNet());
                DropItem(new SlayerDeed());
                DropItem(new SoulStone());
                DropItem(new SpecialJars());
                DropItem(new Spoon());
                DropItem(new SpoonLeft());
                DropItem(new SpoonRight());
                DropItem(new Springs());
               
                DropItem(new StoneStatueDeed());
                DropItem(new StuffingBasket());
             
                DropItem(new SummonPrison());
                DropItem(new TelescopeAddonDeed());
                DropItem(new ToolKit());
                DropItem(new TormentedChains());
            
                DropItem(new TrophyBase());
                DropItem(new UnfinishedBarrel());
                DropItem(new UnsettlingPortraitDeed());
                DropItem(new Whip());
             
                DropItem(new WinterGiftPackage2003());
                DropItem(new WizardsStatue());
                DropItem(new Wool{ Amount = amount });
                DropItem(new WritingBook());
            
                        

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Junks(Serial serial) : base(serial)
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