using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Leathers : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Leathers()
        {
            m_Opened = false;
            Name = "Leathers";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;

                DropItem(new BarbedLeather{ Amount = amount});
                DropItem(new HornedLeather{ Amount = amount});
                DropItem(new Leather{ Amount = amount});
                DropItem(new SpinedLeather{ Amount = amount});
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Leathers(Serial serial) : base(serial)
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