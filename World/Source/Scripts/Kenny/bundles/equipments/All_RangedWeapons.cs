using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_RangedWeapons : EquipmentBundle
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
               
                 int amount = 50;

                DropItem(new Arrow{Amount = amount});
                DropItem(new Bolt{Amount = amount});
                DropItem(new Bow());
                DropItem(new CompositeBow());
                DropItem(new Crossbow());
                DropItem(new ElvenCompositeLongbow());
                DropItem(new Harpoon());
                DropItem(new HarpoonRope{Amount = amount});
                DropItem(new HeavyCrossbow());
                DropItem(new JukaBow());
                DropItem(new KilrathiGun());
                DropItem(new KilrathiHeavyGun());
                DropItem(new MagicalShortbow());
                DropItem(new MagicQuiver());
                DropItem(new ManyArrows100());
                DropItem(new ManyArrows1000());
                DropItem(new ManyBolts100());
                DropItem(new ManyBolts1000());
                DropItem(new RepeatingCrossbow());
                DropItem(new Shuriken());
                DropItem(new ThrowingGloves());
                DropItem(new ThrowingWeapon{Amount = amount});
                DropItem(new Yumi());
                DropItem(new MageEye(amount));
                DropItem(new WizardStick());
                DropItem(new WizardStaff());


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