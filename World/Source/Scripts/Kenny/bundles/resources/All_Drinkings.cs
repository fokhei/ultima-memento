using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Drinkings : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Drinkings()
        {
            m_Opened = false;
            Name = "Drinkings";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AdmiralsHeartyRum());
                DropItem(new CeramicMug());
                //DropItem(new Glass());
                DropItem(new GlassMug());
                DropItem(new Goblet());
                DropItem(new PewterMug());
                DropItem(new Pitcher());
                DropItem(new BeverageBottle());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Drinkings(Serial serial) : base(serial)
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