using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Ingots : ResourceBundle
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
                DropItem(new IronIngot{ Amount = amount});
                DropItem(new DullCopperIngot{ Amount = amount});
                DropItem(new ShadowIronIngot{ Amount = amount});
                DropItem(new CopperIngot{ Amount = amount});
                DropItem(new BronzeIngot{ Amount = amount});
                DropItem(new GoldIngot{ Amount = amount});
                DropItem(new AgapiteIngot{ Amount = amount});
                DropItem(new VeriteIngot{ Amount = amount});
                DropItem(new ValoriteIngot{ Amount = amount});
                DropItem(new NepturiteIngot{ Amount = amount});
                DropItem(new ObsidianIngot{ Amount = amount});
                DropItem(new SteelIngot{ Amount = amount});
                DropItem(new BrassIngot{ Amount = amount});
                DropItem(new MithrilIngot{ Amount = amount});
                DropItem(new DwarvenIngot{ Amount = amount});
                DropItem(new XormiteIngot{ Amount = amount});
                DropItem(new AgriniumIngot{ Amount = amount});
                DropItem(new BeskarIngot{ Amount = amount});
                DropItem(new CarboniteIngot{ Amount = amount});
                DropItem(new CortosisIngot{ Amount = amount});
                DropItem(new DurasteelIngot{ Amount = amount});
                DropItem(new DuriteIngot{ Amount = amount});
                DropItem(new FariumIngot{ Amount = amount});
                DropItem(new LaminasteelIngot{ Amount = amount});
                DropItem(new NeuraniumIngot{ Amount = amount});
                DropItem(new PhrikIngot{ Amount = amount});
                DropItem(new PromethiumIngot{ Amount = amount});
                DropItem(new QuadraniumIngot{ Amount = amount});
                DropItem(new SongsteelIngot{ Amount = amount});
                DropItem(new TitaniumIngot{ Amount = amount});
                DropItem(new TrimantiumIngot{ Amount = amount});
                DropItem(new XonoliteIngot{ Amount = amount});
                            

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