using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Horrors : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Horrors()
        {
            m_Opened = false;
            Name = "Horrors";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AwesomeDisturbingPortraitDeed());
                DropItem(new BedOfNailsDeed());
                DropItem(new BlackCatStatue());
                DropItem(new BloodPentagramDeed());
                DropItem(new BloodyPentagramDeed());
                DropItem(new BloodyTableAddonDeed());
                DropItem(new BoneCouchDeed());
                DropItem(new BoneTableDeed());
                DropItem(new BoneThroneDeed());
                DropItem(new BurningScarecrowA());
                DropItem(new CreepyPortraitDeed());
                DropItem(new DaemonDartBoardEastDeed());
                DropItem(new DeadBodyEWDeed());
                DropItem(new DeadBodyNSDeed());
                DropItem(new DisturbingPortraitDeed());
                DropItem(new DyingPlant());
                DropItem(new EerieGhost());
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
                DropItem(new EvilItems());
                DropItem(new GrimWarning());
                DropItem(new GuillotineDeed());
                DropItem(new halloween_block_eastAddonDeed());
                DropItem(new halloween_coffin_eastAddonDeed());
                DropItem(new halloween_covered_chair());
                DropItem(new halloween_devil_face());
                DropItem(new halloween_HauntedMirror1());
                DropItem(new halloween_HauntedMirror2());
                DropItem(new halloween_ruined_bookcase());
                DropItem(new halloween_shackles());
                DropItem(new HalloweenBlood());
                DropItem(new HalloweenBonePileDeed());
                DropItem(new HalloweenChopper());
                DropItem(new HalloweenColumn());
                DropItem(new HalloweenGrave1());
                DropItem(new HalloweenGrave2());
                DropItem(new HalloweenGrave3());
                DropItem(new HalloweenMaiden());
                DropItem(new HalloweenPylon());
                DropItem(new HalloweenPylonFire());
                DropItem(new HalloweenShrineChaosDeed());
                DropItem(new HalloweenSkullPole());
                DropItem(new HalloweenStoneColumn());
                DropItem(new HalloweenStoneSpike());
                DropItem(new HalloweenStoneSpike2());
                DropItem(new HalloweenTortSkel());
                DropItem(new HalloweenWeb());
                DropItem(new HaunterMirrorDeed());
                DropItem(new IronMaidenDeed());
                DropItem(new LargeDyingPlant());
                DropItem(new NecromancerBanner());
                DropItem(new NecromancerTable());
                DropItem(new PumpkinScarecrow());
                DropItem(new RuinedTapestry());
                DropItem(new SacrificialAltarDeed());
                DropItem(new ScarecrowDeed());
                DropItem(new SkullsOnPike());
                DropItem(new TrainingDaemonEastDeed());
                DropItem(new UnsettlingPortraitDeed());
                DropItem(new WoodenCoffinDeed());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Horrors(Serial serial) : base(serial)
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