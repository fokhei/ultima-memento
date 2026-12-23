using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Granites : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Granites()
        {
            m_Opened = false;
            Name = "Granites";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new AgapiteGranite(amount));
				DropItem(new BronzeGranite(amount));
				DropItem(new CopperGranite(amount));
				DropItem(new DullCopperGranite(amount));
				DropItem(new GoldGranite(amount));
				DropItem(new Granite(amount));
				DropItem(new ShadowIronGranite(amount));
				DropItem(new ValoriteGranite(amount));
				DropItem(new VeriteGranite(amount));
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Granites(Serial serial) : base(serial)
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