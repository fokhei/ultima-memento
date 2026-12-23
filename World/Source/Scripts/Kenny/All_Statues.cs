using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Statues : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Statues()
        {
            m_Opened = false;
            Name = "Statues";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new StatueSouth());
                DropItem(new StatueSouth2());
                DropItem(new StatueNorth());
                DropItem(new StatueWest());
                DropItem(new StatueEast());
                DropItem(new StatueEast2());
                DropItem(new StatueSouthEast());
                DropItem(new BustSouth());
                DropItem(new BustEast());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Statues(Serial serial) : base(serial)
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