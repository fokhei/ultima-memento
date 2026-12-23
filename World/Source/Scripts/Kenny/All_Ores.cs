using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Ores : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Ores()
        {
            m_Opened = false;
            Name = "Ores";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new AgapiteOre{Amount = amount});
				DropItem(new BronzeOre{Amount = amount});
				DropItem(new CopperOre{Amount = amount});
				DropItem(new DullCopperOre{Amount = amount});
				DropItem(new GoldOre{Amount = amount});
				DropItem(new IronOre{Amount = amount});
				DropItem(new ShadowIronOre{Amount = amount});
				DropItem(new ValoriteOre{Amount = amount});
				DropItem(new VeriteOre{Amount = amount});
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Ores(Serial serial) : base(serial)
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