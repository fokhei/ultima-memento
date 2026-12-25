using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Instruments : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Instruments()
        {
            m_Opened = false;
            Name = "Instruments";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new Drums());
                DropItem(new LapHarp());
                DropItem(new Lute());
                DropItem(new TambourineTassel());
                DropItem(new BambooFlute());
                DropItem(new Trumpet());
                DropItem(new Tambourine());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Instruments(Serial serial) : base(serial)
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