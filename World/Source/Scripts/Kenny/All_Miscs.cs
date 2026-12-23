using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Miscs : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Miscs()
        {
            m_Opened = false;
            Name = "Miscs";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new PowerScroll(SkillName.Alchemy, 105));
                DropItem(new ScrollofTranscendence(SkillName.Alchemy, 0.1));
                DropItem(new HenchmanFighterItem());
                DropItem(new HenchmanArcherItem());
                DropItem(new HenchmanWizardItem());
                DropItem(new HenchmanMonsterItem());
                DropItem(new ProspectorsTool());
                DropItem(new PowderOfTemperament());
                DropItem(new ClothingBlessDeed());
                DropItem(new PandorasBox());
                DropItem(new DemonWings());
                DropItem(new WinterGiftPackage2003());
                DropItem(new HalloweenBag());
                DropItem(new ColoredAnvil());
                DropItem(new DeathShroud());
                DropItem(new DupreSuit());
                DropItem(new LordBlackthorneSuit());
                DropItem(new LordBritishSuit());
                DropItem(new Anvil());

               

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Miscs(Serial serial) : base(serial)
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