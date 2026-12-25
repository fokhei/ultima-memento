using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Henchmans : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Henchmans()
        {
            m_Opened = false;
            Name = "Henchmans";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new HenchmanArcherItem());
                DropItem(new HenchmanFighterItem());
                DropItem(new HenchmanMonsterItem());
                DropItem(new HenchmanWizardItem());
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Henchmans(Serial serial) : base(serial)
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