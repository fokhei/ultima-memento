using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_PotsAndPlants : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_PotsAndPlants()
        {
            m_Opened = false;
            Name = "Pots and Plants";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new LargeEmptyPot());
                DropItem(new PottedCactus());
                DropItem(new PottedCactus1());
                DropItem(new PottedCactus2());
                DropItem(new PottedCactus3());
                DropItem(new PottedCactus4());
                DropItem(new PottedCactus5());
                DropItem(new PottedPlant());
                DropItem(new PottedPlant1());
                DropItem(new PottedPlant2());
                DropItem(new PottedTree());
                DropItem(new PottedTree1());
                DropItem(new SmallEmptyPot());
                DropItem(new RedPoinsettia());
                DropItem(new WhitePoinsettia());
                DropItem(new WreathAddon());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_PotsAndPlants(Serial serial) : base(serial)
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