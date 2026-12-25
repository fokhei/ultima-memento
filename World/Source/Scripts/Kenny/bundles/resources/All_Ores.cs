using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Ores : ResourceBundle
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
                DropItem(new IronOre{ Amount = amount });
                DropItem(new DullCopperOre{ Amount = amount });
                DropItem(new ShadowIronOre{ Amount = amount });
                DropItem(new CopperOre{ Amount = amount });
                DropItem(new BronzeOre{ Amount = amount });
                DropItem(new GoldOre{ Amount = amount });
                DropItem(new AgapiteOre{ Amount = amount });
                DropItem(new VeriteOre{ Amount = amount });
                DropItem(new ValoriteOre{ Amount = amount });
                DropItem(new DwarvenOre{ Amount = amount });
                DropItem(new NepturiteOre{ Amount = amount });
                DropItem(new ObsidianOre{ Amount = amount });
                DropItem(new SteelOre{ Amount = amount });
                DropItem(new BrassOre{ Amount = amount });
                DropItem(new MithrilOre{ Amount = amount });
                DropItem(new XormiteOre{ Amount = amount });
                DropItem(new AmethystStone{ Amount = amount });
                DropItem(new EmeraldStone{ Amount = amount });
                DropItem(new GarnetStone{ Amount = amount });
                DropItem(new IceStone{ Amount = amount });
                DropItem(new JadeStone{ Amount = amount });
                DropItem(new MarbleStone{ Amount = amount });
                DropItem(new OnyxStone{ Amount = amount });
                DropItem(new QuartzStone{ Amount = amount });
                DropItem(new RubyStone{ Amount = amount });
                DropItem(new SapphireStone{ Amount = amount });
                DropItem(new SilverStone{ Amount = amount });
                DropItem(new SpinelStone{ Amount = amount });
                DropItem(new StarRubyStone{ Amount = amount });
                DropItem(new TopazStone{ Amount = amount });
                DropItem(new CaddelliteStone{ Amount = amount });
                            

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