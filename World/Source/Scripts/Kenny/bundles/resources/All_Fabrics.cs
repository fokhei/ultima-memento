using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Fabrics : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Fabrics()
        {
            m_Opened = false;
            Name = "Fabrics";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;    
                DropItem(new Fabric{ Amount = amount });
                DropItem(new FurryFabric{ Amount = amount });
                DropItem(new WoolyFabric{ Amount = amount });
                DropItem(new SilkFabric{ Amount = amount });
                DropItem(new HauntedFabric{ Amount = amount });
                DropItem(new ArcticFabric{ Amount = amount });
                DropItem(new PyreFabric{ Amount = amount });
                DropItem(new VenomousFabric{ Amount = amount });
                DropItem(new MysteriousFabric{ Amount = amount });
                DropItem(new VileFabric{ Amount = amount });
                DropItem(new DivineFabric{ Amount = amount });
                DropItem(new FiendishFabric{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Fabrics(Serial serial) : base(serial)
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