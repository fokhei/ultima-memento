using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Skins : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Skins()
        {
            m_Opened = false;
            Name = "Skins";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;
                DropItem(new DemonSkins{ Amount = amount });
                DropItem(new DragonSkins{ Amount = amount });
                DropItem(new NightmareSkins{ Amount = amount });
                DropItem(new SnakeSkins{ Amount = amount });
                DropItem(new TrollSkins{ Amount = amount });
                DropItem(new UnicornSkins{ Amount = amount });
                DropItem(new IcySkins{ Amount = amount });
                DropItem(new LavaSkins{ Amount = amount });
                DropItem(new Seaweeds{ Amount = amount });
                DropItem(new DeadSkins{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Skins(Serial serial) : base(serial)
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