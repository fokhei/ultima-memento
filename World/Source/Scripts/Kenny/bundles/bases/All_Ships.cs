using System;
using Server;
using Server.Items;
using Server.Multis;

namespace Server.Items
{
    public class All_Ships : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Ships()
        {
            m_Opened = false;
            Name = "Ships";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BoatBuild());
                DropItem(new GrapplingHook());
                DropItem(new KeyRing());
                DropItem(new LargeBoatDeed());
                DropItem(new LargeDragonBoatDeed());
                DropItem(new MediumBoatDeed());
                DropItem(new MediumDragonBoatDeed());
                DropItem(new SmallBoatDeed());
                DropItem(new DockingLantern());


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Ships(Serial serial) : base(serial)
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