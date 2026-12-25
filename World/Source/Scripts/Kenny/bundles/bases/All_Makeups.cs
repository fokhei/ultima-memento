using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Makeups : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Makeups()
        {
            m_Opened = false;
            Name = "Makeups";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new GenderPotion());
                DropItem(new HairDye());
                DropItem(new HairDyeBottle());
                DropItem(new HairDyePotion());
                DropItem(new HairOilPotion());
                DropItem(new HairRestylingDeed());
                DropItem(new NameChangeDeed());
                DropItem(new SpecialBeardDye());
                DropItem(new SpecialHairDye());
                DropItem(new TitleChangeDeed());
                DropItem(new DisguiseKit());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Makeups(Serial serial) : base(serial)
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