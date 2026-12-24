using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_AddonDeeds : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_AddonDeeds()
        {
            m_Opened = false;
            Name = "AddonDeeds";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AbbatoirDeed());
                DropItem(new AlchemistTableEastDeed());
                DropItem(new AlchemistTableSouthDeed());
                DropItem(new AnvilEastDeed());
                DropItem(new AnvilSouthDeed());
                DropItem(new ArcaneBookshelfEastDeed());
                DropItem(new ArcaneBookshelfSouthDeed());
                DropItem(new ArcaneCircleDeed());
                DropItem(new ArcanistStatueEastDeed());
                DropItem(new ArcanistStatueSouthDeed());
                DropItem(new ArcheryButteDeed());
                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new BallotBoxDeed());
                DropItem(new BedOfNailsDeed());
                DropItem(new BloodPentagramDeed());
                DropItem(new BloodyTableAddonDeed());
                DropItem(new BoneCouchDeed());
                DropItem(new BoneTableDeed());
                DropItem(new BoneThroneDeed());
                DropItem(new BrocadeGozaMatEastDeed());
                DropItem(new BrocadeGozaMatSouthDeed());
                DropItem(new BrocadeSquareGozaMatEastDeed());
                DropItem(new BrocadeSquareGozaMatSouthDeed());
                DropItem(new BrownBearRugEastDeed());
                DropItem(new BrownBearRugSouthDeed());
                DropItem(new CreepyPortraitDeed());
                DropItem(new DaemonDartBoardEastDeed());
                DropItem(new DaemonDartBoardSouthDeed());
                DropItem(new DarkFlowerTapestryEastDeed());
                DropItem(new DarkFlowerTapestrySouthDeed());
                DropItem(new DartBoardEastDeed());
                DropItem(new DartBoardSouthDeed());
                DropItem(new DeadBodyEWDeed());
                DropItem(new DeadBodyNSDeed());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new ECrystalAltarDeed());
                DropItem(new ECrystalBeggarStatueDeed());
                DropItem(new ECrystalBrazierDeed());
                DropItem(new ECrystalBullDeed());
                DropItem(new ECrystalRunnerStatueDeed());
                DropItem(new ECrystalSupplicantStatueDeed());
                DropItem(new ECrystalTableDeed());
                DropItem(new ECrystalThroneDeed());
                DropItem(new ElvenBedEastDeed());
                DropItem(new ElvenBedSouthDeed());
                DropItem(new ElvenDresserEastDeed());
                DropItem(new ElvenDresserSouthDeed());
                DropItem(new ElvenForgeDeed());
                DropItem(new ElvenLoveseatEastDeed());
                DropItem(new ElvenLoveseatSouthDeed());
                DropItem(new ElvenSpinningwheelEastDeed());
                DropItem(new ElvenSpinningwheelSouthDeed());
                DropItem(new ElvenStoveEastDeed());
                DropItem(new ElvenStoveSouthDeed());
                DropItem(new ElvenWashBasinEastDeed());
                DropItem(new ElvenWashBasinSouthDeed());
                DropItem(new EObsidianPillarDeed());
                DropItem(new EObsidianRockDeed());
                DropItem(new EShadowAltarDeed());
                DropItem(new EShadowBannerDeed());
                DropItem(new EShadowFirePitCrossDeed());
                DropItem(new EShadowFirePitDeed());
                DropItem(new EShadowPillarDeed());
                DropItem(new ESpikeColumnDeed());
                DropItem(new ESpikePostEastDeed());
                DropItem(new ESpikePostSouthDeed());
                DropItem(new EvilFireplaceSouthFaceAddonDeed());
                DropItem(new FancyElvenTableEastDeed());
                DropItem(new FancyElvenTableSouthDeed());
                DropItem(new FlamingHeadDeed());
                DropItem(new FlourMillEastDeed());
                DropItem(new FlourMillSouthDeed());
                DropItem(new GozaMatEastDeed());
                DropItem(new GozaMatSouthDeed());
                DropItem(new GrayBrickFireplaceEastDeed());
                DropItem(new GrayBrickFireplaceSouthDeed());
                DropItem(new GuillotineDeed());
                DropItem(new halloween_block_eastAddonDeed());
                DropItem(new HalloweenBonePileDeed());
                DropItem(new HalloweenShrineChaosDeed());
                DropItem(new HangingSkeletonDeed());
                DropItem(new HaunterMirrorDeed());
                DropItem(new HearthOfHomeFireDeed());
                DropItem(new IronMaidenDeed());
                DropItem(new LargeBedEastDeed());
                DropItem(new LargeBedSouthDeed());
                DropItem(new LargeForgeEastDeed());
                DropItem(new LargeForgeSouthDeed());
                DropItem(new LargeStoneTableEastDeed());
                DropItem(new LargeStoneTableSouthDeed());
                DropItem(new LightFlowerTapestryEastDeed());
                DropItem(new LightFlowerTapestrySouthDeed());
                DropItem(new LoomEastDeed());
                DropItem(new LoomSouthDeed());
                DropItem(new MediumStoneTableEastDeed());
                DropItem(new MediumStoneTableSouthDeed());
                DropItem(new MediumStretchedHideEastDeed());
                DropItem(new MediumStretchedHideSouthDeed());
                DropItem(new MiniHouseDeed());
                DropItem(new MongbatDartBoardEastDeed());
                DropItem(new MongbatDartBoardSouthDeed());
                DropItem(new OrnateElvenTableEastDeed());
                DropItem(new OrnateElvenTableSouthDeed());
                DropItem(new ParrotPerchDeed());
                DropItem(new PentagramDeed());
                DropItem(new PickpocketDipEastDeed());
                DropItem(new PickpocketDipSouthDeed());
                DropItem(new PolarBearRugEastDeed());
                DropItem(new PolarBearRugSouthDeed());
                DropItem(new RewardBrazierDeed());
                DropItem(new SacrificialAltarDeed());
                DropItem(new SandstoneFireplaceEastDeed());
                DropItem(new SandstoneFireplaceSouthDeed());
                DropItem(new ScarecrowDeed());
                DropItem(new SmallBedEastDeed());
                DropItem(new SmallBedSouthDeed());
                DropItem(new SmallForgeDeed());
                DropItem(new SmallStretchedHideEastDeed());
                DropItem(new SmallStretchedHideSouthDeed());
                DropItem(new SpinningwheelEastDeed());
                DropItem(new SpinningwheelSouthDeed());
                DropItem(new SquareGozaMatEastDeed());
                DropItem(new SquareGozaMatSouthDeed());
                DropItem(new SquirrelStatueEastDeed());
                DropItem(new SquirrelStatueSouthDeed());
                DropItem(new StoneFireplaceEastDeed());
                DropItem(new StoneFireplaceSouthDeed());
                DropItem(new StoneOvenEastDeed());
                DropItem(new StoneOvenSouthDeed());
                DropItem(new TallElvenBedEastDeed());
                DropItem(new TallElvenBedSouthDeed());
                DropItem(new TrainingDaemonEastDeed());
                DropItem(new TrainingDummyEastDeed());
                DropItem(new TrainingDummySouthDeed());
                DropItem(new UnsettlingPortraitDeed());
                DropItem(new WarriorStatueEastDeed());
                DropItem(new WarriorStatueSouthDeed());
                DropItem(new WaterTroughEastDeed());
                DropItem(new WaterTroughSouthDeed());
                DropItem(new WoodenCoffinDeed());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_AddonDeeds(Serial serial) : base(serial)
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