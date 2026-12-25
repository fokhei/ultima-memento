using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Skeletals : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Skeletals()
        {
            m_Opened = false;
            Name = "Skeletals";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 59;
                DropItem(new BrittleSkeletal{ Amount = amount });
                DropItem(new DrowSkeletal{ Amount = amount });
                DropItem(new OrcSkeletal{ Amount = amount });
                DropItem(new ReptileSkeletal{ Amount = amount });
                DropItem(new OgreSkeletal{ Amount = amount });
                DropItem(new TrollSkeletal{ Amount = amount });
                DropItem(new GargoyleSkeletal{ Amount = amount });
                DropItem(new MinotaurSkeletal{ Amount = amount });
                DropItem(new LycanSkeletal{ Amount = amount });
                DropItem(new SharkSkeletal{ Amount = amount });
                DropItem(new ColossalSkeletal{ Amount = amount });
                DropItem(new MysticalSkeletal{ Amount = amount });
                DropItem(new VampireSkeletal{ Amount = amount });
                DropItem(new LichSkeletal{ Amount = amount });
                DropItem(new SphinxSkeletal{ Amount = amount });
                DropItem(new DevilSkeletal{ Amount = amount });
                DropItem(new DracoSkeletal{ Amount = amount });
                DropItem(new XenoSkeletal{ Amount = amount });
                DropItem(new AndorianSkeletal{ Amount = amount });
                DropItem(new CardassianSkeletal{ Amount = amount });
                DropItem(new MartianSkeletal{ Amount = amount });
                DropItem(new RodianSkeletal{ Amount = amount });
                DropItem(new TuskenSkeletal{ Amount = amount });
                DropItem(new TwilekSkeletal{ Amount = amount });
                DropItem(new XindiSkeletal{ Amount = amount });
                DropItem(new ZabrakSkeletal{ Amount = amount });
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Skeletals(Serial serial) : base(serial)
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