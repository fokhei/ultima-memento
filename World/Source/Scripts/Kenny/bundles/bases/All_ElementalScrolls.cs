using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_ElementalScrolls : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_ElementalScrolls()
        {
            m_Opened = false;
            Name = "Elemental Scrolls";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new Elemental_Apocalypse_Scroll());
                DropItem(new Elemental_Armor_Scroll());
                DropItem(new Elemental_Barrage_Scroll());
                DropItem(new Elemental_Blast_Scroll());
                DropItem(new Elemental_Bolt_Scroll());
                DropItem(new Elemental_Call_Scroll());
                DropItem(new Elemental_Devastation_Scroll());
                DropItem(new Elemental_Echo_Scroll());
                DropItem(new Elemental_Fall_Scroll());
                DropItem(new Elemental_Field_Scroll());
                DropItem(new Elemental_Fiend_Scroll());
                DropItem(new Elemental_Force_Scroll());
                DropItem(new Elemental_Gate_Scroll());
                DropItem(new Elemental_Havoc_Scroll());
                DropItem(new Elemental_Hold_Scroll());
                DropItem(new Elemental_Lord_Scroll());
                DropItem(new Elemental_Mend_Scroll());
                DropItem(new Elemental_Pain_Scroll());
                DropItem(new Elemental_Protection_Scroll());
                DropItem(new Elemental_Purge_Scroll());
                DropItem(new Elemental_Restoration_Scroll());
                DropItem(new Elemental_Rune_Scroll());
                DropItem(new Elemental_Sanctuary_Scroll());
                DropItem(new Elemental_Soul_Scroll());
                DropItem(new Elemental_Spirit_Scroll());
                DropItem(new Elemental_Steed_Scroll());
                DropItem(new Elemental_Storm_Scroll());
                DropItem(new Elemental_Strike_Scroll());
                DropItem(new Elemental_Summon_Scroll());
                DropItem(new Elemental_Void_Scroll());
                DropItem(new Elemental_Wall_Scroll());
                DropItem(new Elemental_Warp_Scroll());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_ElementalScrolls(Serial serial) : base(serial)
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