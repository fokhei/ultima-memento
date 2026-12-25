using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Boards : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Boards()
        {
            m_Opened = false;
            Name = "Boards";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;
                DropItem(new Board { Amount = amount });
                DropItem(new AshBoard { Amount = amount });
                DropItem(new CherryBoard { Amount = amount });
                DropItem(new EbonyBoard { Amount = amount });
                DropItem(new GoldenOakBoard { Amount = amount });
                DropItem(new HickoryBoard { Amount = amount });
                DropItem(new MahoganyBoard { Amount = amount });
                DropItem(new OakBoard { Amount = amount });
                DropItem(new PineBoard { Amount = amount });
                DropItem(new RosewoodBoard { Amount = amount });
                DropItem(new WalnutBoard { Amount = amount });
                DropItem(new DriftwoodBoard { Amount = amount });
                DropItem(new GhostBoard { Amount = amount });
                DropItem(new PetrifiedBoard { Amount = amount });
                DropItem(new ElvenBoard { Amount = amount });
                DropItem(new BorlBoard { Amount = amount });
                DropItem(new CosianBoard { Amount = amount });
                DropItem(new GreelBoard { Amount = amount });
                DropItem(new JaporBoard { Amount = amount });
                DropItem(new KyshyyykBoard { Amount = amount });
                DropItem(new LaroonBoard { Amount = amount });
                DropItem(new TeejBoard { Amount = amount });
                DropItem(new VeshokBoard { Amount = amount });

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Boards(Serial serial) : base(serial)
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