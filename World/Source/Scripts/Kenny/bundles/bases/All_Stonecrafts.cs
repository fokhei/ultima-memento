using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Stonecrafts : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Stonecrafts()
        {
            m_Opened = false;
            Name = "Stonecrafts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BustEast());
                DropItem(new BustSouth());
                DropItem(new StatueEast());
                DropItem(new StatueEast2());
                DropItem(new StatueNorth());
                DropItem(new StatuePegasus());
                DropItem(new StatueSouth());
                DropItem(new StatueSouth2());
                DropItem(new StatueSouthEast());
                DropItem(new StatueWest());
                DropItem(new StoneChair());
                DropItem(new Vase());
                DropItem(new LargeVase());
                DropItem(new StatuePegasus2());
                DropItem(new StatueWest());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Stonecrafts(Serial serial) : base(serial)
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