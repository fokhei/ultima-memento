using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
    public class All_EtherealMounts : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_EtherealMounts()
        {
            m_Opened = false;
            Name = "EtherealMounts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new DeathKnightWarhorse());
                DropItem(new EtherealBeetle());
                DropItem(new EtherealCuSidhe());
                DropItem(new EtherealHiryu());
                DropItem(new EtherealHorse());
                DropItem(new EtherealKirin());
                DropItem(new EtherealLlama());
                DropItem(new EtherealOstard());
                DropItem(new EtherealReptalon());
                DropItem(new EtherealRidgeback());
                DropItem(new EtherealSwampDragon());
                DropItem(new EtherealUnicorn());
                DropItem(new GrizzledMareStatuette());
                DropItem(new PaladinWarhorse());
                DropItem(new Warhorse());
                DropItem(new RideablePolarBear());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_EtherealMounts(Serial serial) : base(serial)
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