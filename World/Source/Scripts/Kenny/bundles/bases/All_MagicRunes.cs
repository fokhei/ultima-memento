using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_MagicRunes : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_MagicRunes()
        {
            m_Opened = false;
            Name = "MagicRunes";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new MagicRuneBag());
                DropItem(new An());
                DropItem(new Bet());
                DropItem(new Corp());
                DropItem(new Des());
                DropItem(new Ex());
                DropItem(new Flam());
                DropItem(new Grav());
                DropItem(new Hur());
                DropItem(new In());
                DropItem(new Jux());
                DropItem(new Kal());
                DropItem(new Lor());
                DropItem(new Mani());
                DropItem(new Nox());
                DropItem(new Ort());
                DropItem(new Por());
                DropItem(new Quas());
                DropItem(new Rel());
                DropItem(new Sanct());
                DropItem(new Tym());
                DropItem(new Uus());
                DropItem(new Vas());
                DropItem(new Wis());
                DropItem(new Xen());
                DropItem(new Ylem());
                DropItem(new Zu());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_MagicRunes(Serial serial) : base(serial)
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