using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_RangedWeapons : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_RangedWeapons()
        {
            m_Opened = false;
            Name = "RangedWeapons";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
               
                DropItem(new Bow());
                DropItem(new CompositeBow());
                DropItem(new Crossbow());
                DropItem(new HeavyCrossbow());
                DropItem(new KilrathiGun());
                DropItem(new KilrathiHeavyGun());
                DropItem(new MagicalShortbow());
                DropItem(new RepeatingCrossbow());
                DropItem(new Shuriken());
                DropItem(new ThrowingGloves());
                DropItem(new ThrowingGloves());
                DropItem(new Yumi());
                DropItem(new MagicQuiver());
                DropItem(new ElvenCompositeLongbow());
                DropItem(new JukaBow());

                int amount = 50;
                DropItem(new Arrow(amount));
                DropItem(new Bolt(amount));
                DropItem(new ThrowingWeapon(amount));


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_RangedWeapons(Serial serial) : base(serial)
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