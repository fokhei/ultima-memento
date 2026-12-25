using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Horrors : BaseBundle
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

                DropItem(new BloodyPentagramDeed());
                DropItem(new EerieGhost());
                DropItem(new EvilIdolSkull());
                DropItem(new GrimWarning());
                DropItem(new halloween_coffin_eastAddonDeed());
                DropItem(new halloween_devil_face());
                DropItem(new halloween_HauntedMirror1());
                DropItem(new halloween_HauntedMirror2());
                DropItem(new HalloweenBlood());
                DropItem(new HalloweenChopper());
                DropItem(new HalloweenColumn());
                DropItem(new HalloweenGrave1());
                DropItem(new HalloweenGrave2());
                DropItem(new HalloweenGrave3());
                DropItem(new HalloweenMaiden());
                DropItem(new HalloweenPylon());
                DropItem(new HalloweenSkullPole());
                DropItem(new HalloweenStoneColumn());
                DropItem(new HalloweenStoneSpike());
                DropItem(new HalloweenStoneSpike2());
                DropItem(new HalloweenTortSkel());      
                DropItem(new HalloweenWeb());
                DropItem(new NecromancerBanner());
                DropItem(new PumpkinScarecrow());
                DropItem(new RuinedTapestry());
                DropItem(new SkullPole());
                DropItem(new SkullsOnPike());
                DropItem(new WallBlood());
                DropItem(new WindSpirit());

                DropItem(new GruesomeStandardArtifact());
                DropItem(new CocoonArtifact());
                DropItem(new DirtyFrypan());
                DropItem(new DirtyKettle());
                DropItem(new DirtyPan());
                DropItem(new DirtySmallRoundPot());
                DropItem(new DirtyPot());
                DropItem(new DirtySmallPot());
                DropItem(new EggCaseArtifact());
                DropItem(new Head());
                DropItem(new LeftArm());
                DropItem(new LeftLeg());

                DropItem(new RightArm());
                DropItem(new RightLeg());
                DropItem(new SkinnedDeerArtifact());
                DropItem(new SkinnedGoatArtifact());
                DropItem(new Torso());
                DropItem(new halloween_shackles());
                DropItem(new TormentedChains());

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