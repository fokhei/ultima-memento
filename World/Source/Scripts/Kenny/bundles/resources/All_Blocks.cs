using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Blocks : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Blocks()
        {
            m_Opened = false;
            Name = "Blocks";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 50;
                DropItem(new AmethystBlocks{ Amount = amount });
                DropItem(new EmeraldBlocks{ Amount = amount });
                DropItem(new GarnetBlocks{ Amount = amount });
                DropItem(new IceBlocks{ Amount = amount });
                DropItem(new JadeBlocks{ Amount = amount });
                DropItem(new MarbleBlocks{ Amount = amount });
                DropItem(new OnyxBlocks{ Amount = amount });
                DropItem(new QuartzBlocks{ Amount = amount });
                DropItem(new RubyBlocks{ Amount = amount });
                DropItem(new SapphireBlocks{ Amount = amount });
                DropItem(new SilverBlocks{ Amount = amount });
                DropItem(new SpinelBlocks{ Amount = amount });
                DropItem(new StarRubyBlocks{ Amount = amount });
                DropItem(new TopazBlocks{ Amount = amount });
                DropItem(new CaddelliteBlocks{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Blocks(Serial serial) : base(serial)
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