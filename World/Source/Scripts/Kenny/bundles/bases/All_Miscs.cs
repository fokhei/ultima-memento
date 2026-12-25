using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Miscs : BaseBundle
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

                DropItem(new AlternateRealityMap());
                DropItem(new Beeswax());
                DropItem(new BlackCatStatue());
                DropItem(new Bone());
                DropItem(new BurningScarecrowA());
                DropItem(new BurningScarecrowB());
                DropItem(new Cards());
                DropItem(new Cards2());
                DropItem(new Cards3());
                DropItem(new Cards4());
                DropItem(new CarpetBuild());
                DropItem(new CrossbowBolts());
                DropItem(new DecoArrowShafts());
                DropItem(new DecoBlackmoor());
                DropItem(new DecoBloodspawn());
                DropItem(new DecoBrimstone());
                DropItem(new DecoCards5());
                DropItem(new DecoCrystalBall());
                DropItem(new DecoDragonsBlood());
                DropItem(new DecoDragonsBlood2());
                DropItem(new DecoEyeOfNewt());
                DropItem(new DecoMagicalCrystal());
                DropItem(new DecoObsidian());
                DropItem(new DecoPumice());
                DropItem(new DecoSpittoon());
                DropItem(new DecoWyrmsHeart());
                DropItem(new DirtPatch());
                DropItem(new DruidMirror());
                DropItem(new EmptyToolKit());
                DropItem(new EmptyToolKit2());
                DropItem(new FireHorn());
                DropItem(new GoldBricks());
                DropItem(new HalloweenPylonFire());
                DropItem(new OilCloth());
                DropItem(new PaintCanvas());
                DropItem(new PaintsAndBrush());
                DropItem(new Pillows());
                DropItem(new PlayingCards());
                DropItem(new PlayingCards2());
                DropItem(new PotionKeg());
                DropItem(new RoseEastLargeAddonDeed());
                DropItem(new RoseEastSmallAddonDeed());
                DropItem(new RoseSouthLargeAddonDeed());
                DropItem(new RoseSouthSmallAddonDeed());
                DropItem(new StoneStatueDeed());
                DropItem(new StuffingBasket());
                DropItem(new TelescopeAddonDeed());
                DropItem(new ToolKit());
                DropItem(new TormentedChains());
                DropItem(new UnfinishedBarrel());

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