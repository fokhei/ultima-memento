using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Miscs : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Miscs()
        {
            m_Opened = false;
            Name = "Miscs";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new SpecialJars());
                DropItem(new AlternateRealityMap());
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new Beeswax());
                DropItem(new BlackCatStatue());
                DropItem(new Bone());
                DropItem(new BurningScarecrowA());
                
                DropItem(new CarpetBuild());
                DropItem(new CeramicMug());
                DropItem(new ConsecratedBowString());
                DropItem(new ConsecratedSharpeningStone());
                DropItem(new ConsecratedWeightingStone());
                DropItem(new CreepyPortraitDeed());
                DropItem(new CrossbowBolts());
                DropItem(new CrystallineJar());
                DropItem(new DecoArrowShafts());
              
                
                DropItem(new OrientalItems());
                DropItem(new DecoStatueDeed());
                DropItem(new DenseBowString());
                DropItem(new DenseSharpeningStone());
                DropItem(new DenseWeightingStone());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DragonOrbStatue());
                DropItem(new DruidMirror());
                DropItem(new ElementalBowString());
                DropItem(new ElementalSharpeningStone());
                DropItem(new ElementalWeightingStone());
                DropItem(new FireHorn());
                DropItem(new Flax{ Amount = 10 });
                DropItem(new GemOfSeeing());
                DropItem(new GlassMug());
                DropItem(new GoldBricks());
                DropItem(new halloween_shackles());
                DropItem(new HalloweenBag());
                DropItem(new HalloweenPylonFire());
                DropItem(new HeavyBowString());
                DropItem(new HeavySharpeningStone());
                DropItem(new HeavyWeightingStone());
                DropItem(new HorseArmor());
                DropItem(new LuckyHorseShoes());
                DropItem(new MagicalWand());
                DropItem(new MagicSkeltonsKey());
                DropItem(new MalletStake());
                DropItem(new MasterSkeletonsKey());
                DropItem(new MonsterStatueDeed());
                DropItem(new MoonStone());
                DropItem(new MountingBase());
                DropItem(new MyCircusTentEastAddonDeed());
                DropItem(new MyTentSouthAddonDeed());
                DropItem(new OilCloth());
                DropItem(new OrigamiPaper());
                DropItem(new PaintCanvas());
                DropItem(new Pillows());
                DropItem(new PowderOfTemperament());
                DropItem(new PowerScroll(SkillName.Alchemy, 105));
                DropItem(new RecallRune());
                DropItem(new WinterGiftPackage2003());
                DropItem(new RoseEastLargeAddonDeed());
                DropItem(new RoseEastSmallAddonDeed());
                DropItem(new RoseSouthLargeAddonDeed());
                DropItem(new RoseSouthSmallAddonDeed());
                DropItem(new RoughBowString());
                DropItem(new RoughSharpeningStone());
                DropItem(new RoughWeightingStone());
                DropItem(new Runebook());
                DropItem(new RustyJunk());
                DropItem(new ScrollofTranscendence(SkillName.Alchemy, 0.1));
                DropItem(new SkeletonsKey());
                DropItem(new SlayerDeed());
                DropItem(new StoneStatueDeed());
                DropItem(new StuffingBasket());
                DropItem(new SummonPrison());
                DropItem(new TelescopeAddonDeed());
                DropItem(new ToolKit());
                DropItem(new TormentedChains());
                DropItem(new TrophyBase());
                DropItem(new UnfinishedBarrel());
                DropItem(new UnsettlingPortraitDeed());
                DropItem(new WizardsStatue());
                DropItem(new MapRanger());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Miscs(Serial serial) : base(serial)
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