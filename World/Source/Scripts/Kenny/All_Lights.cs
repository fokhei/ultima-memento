using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Lights : Bag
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
                DropItem(new BrazierTall());
                DropItem(new Candelabra());
                DropItem(new CandelabraStand());
                DropItem(new Candle());
                DropItem(new CandleLarge());
                DropItem(new CandleLong());
                DropItem(new CandleShort());
                DropItem(new CandleSkull());
                DropItem(new HangingLantern());
                DropItem(new HeatingStand());
                DropItem(new LampPost1());
                DropItem(new LampPost2());
                DropItem(new LampPost3());
                DropItem(new Lantern());
                DropItem(new PaperLantern());
                DropItem(new RedHangingLantern());
                DropItem(new RoundPaperLantern());
                DropItem(new ShojiLantern());
                DropItem(new Torch());
                DropItem(new WallSconce());
                DropItem(new WallTorch());
                DropItem(new WhiteHangingLantern());
                DropItem(new ColoredWallTorch());
                DropItem(new BrazierArtifact());
                DropItem(new CandelabraOfSouls());
                DropItem(new LampPostArtifact());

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