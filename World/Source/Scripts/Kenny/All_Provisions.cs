using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Provisions : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Provisions()
        {
            m_Opened = false;
            Name = "Provisions";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;

                DropItem(new Arrow(amount));
                DropItem(new Backpack());
                DropItem(new Bag());
                DropItem(new Bandage(amount));
                DropItem(new Bedroll());
                DropItem(new Bolt(amount));
                DropItem(new CampersTent());
                DropItem(new Candle());
                DropItem(new GrapplingHook());
                DropItem(new HarpoonRope(amount));
                DropItem(new Kindling(amount));
                DropItem(new Lantern());
                DropItem(new Lockpick(amount));
                DropItem(new MageEye(amount));
                DropItem(new SmallCrate());
                DropItem(new SmallTent());
                DropItem(new SpoolOfThread(amount));
                DropItem(new Spyglass());
                DropItem(new TenFootPole());
                DropItem(new ThrowingWeapon(amount));
                DropItem(new Torch());
                DropItem(new WoodenBox());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Provisions(Serial serial) : base(serial)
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