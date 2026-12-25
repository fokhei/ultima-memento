using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Suits : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Suits()
        {
            m_Opened = false;
            Name = "Suits";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new DupreSuit());
                DropItem(new LordBlackthorneSuit());
                DropItem(new LordBritishSuit());
                DropItem(new DeathShroud());

               for (int i = 0; i <=25; i++) {
                HalloweenCostume costume = new HalloweenCostume((HalloweenCostumeType)i);
                DropItem(costume);
               }
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Suits(Serial serial) : base(serial)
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