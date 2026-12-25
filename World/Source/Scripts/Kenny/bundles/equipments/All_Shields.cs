using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Shields : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Shields()
        {
            m_Opened = false;
            Name = "Shields";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BronzeShield());
                DropItem(new Buckler());
                DropItem(new HeaterShield());
                DropItem(new MetalShield());
                DropItem(new MetalKiteShield());
                DropItem(new WoodenKiteShield());
                DropItem(new WoodenShield());
                DropItem(new SunShield());
                DropItem(new VirtueShield());
                DropItem(new ChaosShield());
                DropItem(new OrderShield());
                DropItem(new RoyalShield());
                DropItem(new GuardsmanShield());
                DropItem(new ElvenShield());
                DropItem(new DarkShield());
                DropItem(new CrestedShield());
                DropItem(new ChampionShield());
                DropItem(new JeweledShield());
                DropItem(new ScalemailShield());
                DropItem(new ScaledShield());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Shields(Serial serial) : base(serial)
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