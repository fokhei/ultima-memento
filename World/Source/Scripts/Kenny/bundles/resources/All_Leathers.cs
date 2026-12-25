using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Leathers : ResourceBundle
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

                DropItem(new Leather{ Amount = amount });
                DropItem(new HornedLeather{ Amount = amount });
                DropItem(new BarbedLeather{ Amount = amount });
                DropItem(new NecroticLeather{ Amount = amount });
                DropItem(new VolcanicLeather{ Amount = amount });
                DropItem(new FrozenLeather{ Amount = amount });
                DropItem(new GoliathLeather{ Amount = amount });
                DropItem(new DraconicLeather{ Amount = amount });
                DropItem(new HellishLeather{ Amount = amount });
                DropItem(new SpinedLeather{ Amount = amount });
                DropItem(new DinosaurLeather{ Amount = amount });
                DropItem(new AlienLeather{ Amount = amount });
                DropItem(new AdesoteLeather{ Amount = amount });
                DropItem(new BiomeshLeather{ Amount = amount });
                DropItem(new CerlinLeather{ Amount = amount });
                DropItem(new DurafiberLeather{ Amount = amount });
                DropItem(new FlexicrisLeather{ Amount = amount });
                DropItem(new HyperclothLeather{ Amount = amount });
                DropItem(new NylarLeather{ Amount = amount });
                DropItem(new NyloniteLeather{ Amount = amount });
                DropItem(new PolyfiberLeather{ Amount = amount });
                DropItem(new SynclothLeather{ Amount = amount });
                DropItem(new ThermoweaveLeather{ Amount = amount });
            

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