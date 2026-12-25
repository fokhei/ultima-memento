using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Spellbooks : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Spellbooks()
        {
            m_Opened = false;
            Name = "Spellbooks";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BookOfBushido());
                DropItem(new BookOfChivalry());
                DropItem(new BookOfNinjitsu());
                DropItem(new DeathKnightSpellbook());
                DropItem(new ElementalSpellbook());	
                DropItem(new HolyManSpellbook());
                DropItem(new JediSpellbook());
                DropItem(new MysticSpellbook());
                DropItem(new NecromancerSpellbook());
                DropItem(new SongBook());
                DropItem(new Spellbook());
                DropItem(new SythSpellbook());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Spellbooks(Serial serial) : base(serial)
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