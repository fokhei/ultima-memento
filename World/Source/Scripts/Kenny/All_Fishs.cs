using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Fishs : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Fishs()
        {
            m_Opened = false;
            Name = "Fishs";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new BigFish{ Amount = amount});
				DropItem(new Fish{ Amount = amount});
				DropItem(new PeculiarFish());
				DropItem(new PrizedFish());
				DropItem(new TrulyRareFish());
				DropItem(new WondrousFish());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Fishs(Serial serial) : base(serial)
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