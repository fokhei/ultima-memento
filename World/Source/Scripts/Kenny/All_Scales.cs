using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Scales : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Scales()
        {
            m_Opened = false;
            Name = "Scales";
            
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new BlackScales{Amount = amount});
				DropItem(new BlueScales{Amount = amount});
				DropItem(new GreenScales{Amount = amount});
				DropItem(new RedScales{Amount = amount});
				DropItem(new WhiteScales{Amount = amount});
				DropItem(new YellowScales{Amount = amount});
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Scales(Serial serial) : base(serial)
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