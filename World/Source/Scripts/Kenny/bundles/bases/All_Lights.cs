using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Lights : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Lights()
        {
            m_Opened = false;
            Name = "Lights";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

               
                DropItem(new Brazier());
                DropItem(new BrazierArtifact());
                DropItem(new BrazierTall());
                DropItem(new Candelabra());
                DropItem(new CandelabraOfSouls());
                DropItem(new CandelabraStand());
                DropItem(new Candle());
                DropItem(new CandleLarge());
                DropItem(new CandleLong());
                DropItem(new CandleShort());
                DropItem(new CandleSkull());
                DropItem(new ColoredWallTorch());
                DropItem(new GothicCandelabraA());
                DropItem(new GothicCandelabraB());
                DropItem(new HangingLantern());
                DropItem(new HeatingStand());
                DropItem(new LampPost1());
                DropItem(new LampPost2());
                DropItem(new LampPost3());
                DropItem(new LampPostArtifact());
                DropItem(new Lantern());
                DropItem(new light_dragon_brazier());
                DropItem(new PaperLantern());
                DropItem(new RedHangingLantern());
                DropItem(new RoundPaperLantern());
                DropItem(new ShojiLantern());
                DropItem(new Torch());
                DropItem(new TowerLantern());
                DropItem(new WallSconce());
                DropItem(new WallTorch());
                DropItem(new WhiteHangingLantern());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Lights(Serial serial) : base(serial)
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