using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Gems : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Gems()
        {
            m_Opened = false;
            Name = "Gems";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int ampunt = 50;
                DropItem(new Amber(ampunt));
                DropItem(new Amethyst(ampunt));
                DropItem(new Citrine(ampunt));
                DropItem(new Diamond(ampunt));
                DropItem(new Emerald(ampunt));
                DropItem(new Ruby(ampunt));
                DropItem(new Sapphire(ampunt));
                DropItem(new StarSapphire(ampunt));
                DropItem(new Tourmaline(ampunt));

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Gems(Serial serial) : base(serial)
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