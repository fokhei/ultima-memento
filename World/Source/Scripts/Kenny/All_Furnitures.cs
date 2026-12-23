using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Furnitures : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Furnitures()
        {
            m_Opened = false;
            Name = "Furnitures";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BambooChair());
                DropItem(new Easle());
                DropItem(new FancyWoodenChairCushion());
                DropItem(new FootStool());
                DropItem(new LargeTable());
                DropItem(new Nightstand());
                DropItem(new ShortMusicStand());
                DropItem(new Stool());
                DropItem(new TallMusicStand());
                DropItem(new Throne());
                DropItem(new WoodenBench());
                DropItem(new WoodenChair());
                DropItem(new WoodenChairCushion());
                DropItem(new WoodenThrone());
                DropItem(new WritingTable());
                DropItem(new YewWoodTable());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Furnitures(Serial serial) : base(serial)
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