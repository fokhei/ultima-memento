using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Rares : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Rares()
        {
            m_Opened = false;
            Name = "Rares";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AlternateRealityMap());
                DropItem(new ArmsBarrel());
                DropItem(new ArtifactManual());
                DropItem(new BoatBuild());
                DropItem(new BrokenArmoireDeed());
                DropItem(new BrokenBedDeed());
                DropItem(new BrokenBookcaseDeed());
                DropItem(new BrokenChestOfDrawersDeed());
                DropItem(new BrokenCoveredChairDeed());
                DropItem(new BrokenFallenChairDeed());
                DropItem(new BrokenVanityDeed());
                DropItem(new Candelabra());
                DropItem(new CandelabraStand());
                DropItem(new CandleLarge());
                DropItem(new CarpetBuild());
                DropItem(new ConsecratedBowString());
                DropItem(new ConsecratedSharpeningStone());
                DropItem(new ConsecratedWeightingStone());
                DropItem(new CrystallineJar());
                DropItem(new DenseBowString());
                DropItem(new DenseSharpeningStone());
                DropItem(new DenseWeightingStone());
                DropItem(new DockingLantern());
                DropItem(new DwarvenForge());
                DropItem(new ECrystalAltarDeed());
                DropItem(new ECrystalBeggarStatueDeed());
                DropItem(new ECrystalBrazierDeed());
                DropItem(new ECrystalBullDeed());
                DropItem(new ECrystalRunnerStatueDeed());
                DropItem(new ECrystalSupplicantStatueDeed());
                DropItem(new ECrystalTableDeed());
                DropItem(new ECrystalThroneDeed());
                DropItem(new ElementalBowString());
                DropItem(new ElementalSharpeningStone());
                DropItem(new ElementalWeightingStone());
                DropItem(new GolemManual());
                DropItem(new GothicCandelabraA());
                DropItem(new GothicCandelabraB());
                DropItem(new HairDyeBottle());
                DropItem(new HeavyBowString());
                DropItem(new HeavySharpeningStone());
                DropItem(new HeavyWeightingStone());
                DropItem(new InvulnerabilityPotion());
                DropItem(new LargeHollowBook());
                DropItem(new light_dragon_brazier());
                DropItem(new MagicalDyes());
                DropItem(new MagicalWand());
                DropItem(new MagicalWand());
                DropItem(new MagicPigment());
                DropItem(new MagicSkeltonsKey());
                DropItem(new MalletStake());
                DropItem(new ManyArrows100());
                DropItem(new ManyBolts100());
                DropItem(new MasterSkeletonsKey());
                DropItem(new MoonStone());
                DropItem(new MountingBase());
                DropItem(new MyCircusTentEastAddonDeed());
                DropItem(new MyTentSouthAddonDeed());
                DropItem(new NecromancerBarrel());
                DropItem(new PaintCanvas());
                DropItem(new RareAnvil());
                DropItem(new RecallRune());
                DropItem(new RoseEastLargeAddonDeed());
                DropItem(new RoseEastSmallAddonDeed());
                DropItem(new RoseSouthLargeAddonDeed());
                DropItem(new RoseSouthSmallAddonDeed());
                DropItem(new RoughBowString());
                DropItem(new RoughSharpeningStone());
                DropItem(new RoughWeightingStone());
                DropItem(new Runebook());
                DropItem(new SkeletonsKey());
                DropItem(new SlaversNet());
                DropItem(new SmallHollowBook());
                DropItem(new StandingBrokenChairDeed());
                DropItem(new StuffingBasket());
                DropItem(new SummonPrison());
                DropItem(new TelescopeAddonDeed());
                DropItem(new TrapKit());
                DropItem(new TrophyBase());
                DropItem(new UnusualDyes());
                DropItem(new CopperWire());
                DropItem(new GoldWire());
                DropItem(new IronWire());
                DropItem(new PaintsAndBrush());
                DropItem(new Rope());
                DropItem(new SilverWire());
                DropItem(new Whip());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Rares(Serial serial) : base(serial)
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