using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Granites : ResourceBundle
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
                DropItem(new Granite{ Amount = amount });
                DropItem(new DullCopperGranite{ Amount = amount });
                DropItem(new ShadowIronGranite{ Amount = amount });
                DropItem(new CopperGranite{ Amount = amount });
                DropItem(new BronzeGranite{ Amount = amount });
                DropItem(new GoldGranite{ Amount = amount });
                DropItem(new AgapiteGranite{ Amount = amount });
                DropItem(new VeriteGranite{ Amount = amount });
                DropItem(new ValoriteGranite{ Amount = amount });
                DropItem(new DwarvenGranite{ Amount = amount });
                DropItem(new NepturiteGranite{ Amount = amount });
                DropItem(new ObsidianGranite{ Amount = amount });
                DropItem(new MithrilGranite{ Amount = amount });
                DropItem(new XormiteGranite{ Amount = amount });
                DropItem(new SteelGranite{ Amount = amount });
                DropItem(new BrassGranite{ Amount = amount });
            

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