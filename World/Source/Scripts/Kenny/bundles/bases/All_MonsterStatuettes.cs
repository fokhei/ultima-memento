using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_MonsterStatuettes : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_MonsterStatuettes()
        {
            m_Opened = false;
            Name = "MonsterStatuettes";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                MonsterStatuetteType[] types = new MonsterStatuetteType[] {
                       MonsterStatuetteType.Crocodile,
                        MonsterStatuetteType.Daemon,
                        MonsterStatuetteType.Dragon,
                        MonsterStatuetteType.EarthElemental,
                        MonsterStatuetteType.Ettin,
                        MonsterStatuetteType.Gargoyle,
                        MonsterStatuetteType.Gorilla,
                        MonsterStatuetteType.Lich,
                        MonsterStatuetteType.Lizardman,
                        MonsterStatuetteType.Ogre,
                        MonsterStatuetteType.Orc,
                        MonsterStatuetteType.Ratman,
                        MonsterStatuetteType.Skeleton,
                        MonsterStatuetteType.Troll,
                        MonsterStatuetteType.Cow,
                        MonsterStatuetteType.Zombie,
                        MonsterStatuetteType.Llama,
                        MonsterStatuetteType.Ophidian,
                        MonsterStatuetteType.Reaper,
                        MonsterStatuetteType.Mongbat,
                        MonsterStatuetteType.Gazer,
                        MonsterStatuetteType.FireElemental,
                        MonsterStatuetteType.Wolf,
                        MonsterStatuetteType.PhillipsWoodenSteed,
                        MonsterStatuetteType.Seahorse,
                        MonsterStatuetteType.Harrower,
                        MonsterStatuetteType.Efreet,
                        MonsterStatuetteType.Slime,
                        MonsterStatuetteType.PlagueBeast,
                        MonsterStatuetteType.RedDeath,
                        MonsterStatuetteType.Spider,
                        MonsterStatuetteType.OphidianArchMage,
                        MonsterStatuetteType.OphidianWarrior,
                        MonsterStatuetteType.OphidianKnight,
                        MonsterStatuetteType.OphidianMage,
                        MonsterStatuetteType.DreadHorn,
                        MonsterStatuetteType.Minotaur
                };


                foreach (var type in types)
                {
                    DropItem(new MonsterStatuette(type));
                }

              
                DropItem(new SmallStatueDragon());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_MonsterStatuettes(Serial serial) : base(serial)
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