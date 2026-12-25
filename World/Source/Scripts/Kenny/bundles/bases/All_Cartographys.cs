using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Cartographys : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Cartographys()
        {
            m_Opened = false;
            Name = "Cartographys";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BlankMap());
                DropItem(new CityMap());
                DropItem(new IndecipherableMap());
                DropItem(new LocalMap());
                DropItem(new MapItem());
                DropItem(new SeaChart());
                DropItem(new WorldMap());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Cartographys(Serial serial) : base(serial)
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