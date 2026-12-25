using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Logs : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Logs()
        {
            m_Opened = false;
            Name = "Logs";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new Log{ Amount = amount });
                DropItem(new AshLog{ Amount = amount });
                DropItem(new CherryLog{ Amount = amount });
                DropItem(new EbonyLog{ Amount = amount });
                DropItem(new GoldenOakLog{ Amount = amount });
                DropItem(new HickoryLog{ Amount = amount });
                DropItem(new MahoganyLog{ Amount = amount });
                DropItem(new OakLog{ Amount = amount });
                DropItem(new PineLog{ Amount = amount });
                DropItem(new RosewoodLog{ Amount = amount });
                DropItem(new WalnutLog{ Amount = amount });
                DropItem(new ElvenLog{ Amount = amount });
                DropItem(new GhostLog{ Amount = amount });
                DropItem(new PetrifiedLog{ Amount = amount });
                DropItem(new DriftwoodLog{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Logs(Serial serial) : base(serial)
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