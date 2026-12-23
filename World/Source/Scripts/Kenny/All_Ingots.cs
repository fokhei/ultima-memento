using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Ingots : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Ingots()
        {
            m_Opened = false;
            Name = "Ingots";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new AgapiteIngot(amount));
				DropItem(new BronzeIngot(amount));
				DropItem(new CopperIngot(amount));
				DropItem(new DullCopperIngot(amount));
				DropItem(new GoldIngot(amount));
				DropItem(new IronIngot(amount));
				DropItem(new ShadowIronIngot(amount));
				DropItem(new ValoriteIngot(amount));
				DropItem(new VeriteIngot(amount));
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Ingots(Serial serial) : base(serial)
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