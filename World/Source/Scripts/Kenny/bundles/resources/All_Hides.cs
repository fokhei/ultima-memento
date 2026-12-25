using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Hides : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Hides()
        {
            m_Opened = false;
            Name = "Hides";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;
                DropItem(new Hides{ Amount = amount });
                DropItem(new HornedHides{ Amount = amount });
                DropItem(new BarbedHides{ Amount = amount });
                DropItem(new NecroticHides{ Amount = amount });
                DropItem(new VolcanicHides{ Amount = amount });
                DropItem(new FrozenHides{ Amount = amount });
                DropItem(new GoliathHides{ Amount = amount });
                DropItem(new DraconicHides{ Amount = amount });
                DropItem(new HellishHides{ Amount = amount });
                DropItem(new SpinedHides{ Amount = amount });
                DropItem(new DinosaurHides{ Amount = amount });
                DropItem(new AlienHides{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Hides(Serial serial) : base(serial)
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