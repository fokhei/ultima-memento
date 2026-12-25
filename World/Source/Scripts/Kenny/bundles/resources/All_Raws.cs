using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Raws : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Raws()
        {
            m_Opened = false;
            Name = "Raws";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 20;
				DropItem(new Fish{ Amount = amount});
                DropItem(new BigFish{ Amount = amount});
                DropItem(new BrightlyColoredEggs());
                DropItem(new CakeMix());
                DropItem(new CookieMix());
                DropItem(new EasterEggs());
                DropItem(new Eggs{ Amount = amount});
                DropItem(new RawBird{ Amount = amount});
                DropItem(new RawChickenLeg{ Amount = amount});
                DropItem(new RawFishSteak{ Amount = amount});
                DropItem(new RawLambLeg{ Amount = amount});
                DropItem(new RawRibs{ Amount = amount});
                DropItem(new UnbakedApplePie());
                DropItem(new UnbakedFruitPie());
                DropItem(new UnbakedMeatPie());
                DropItem(new UnbakedPeachCobbler());
                DropItem(new UnbakedPumpkinPie());
                DropItem(new UnbakedQuiche());
                DropItem(new UncookedCheesePizza());
                DropItem(new UncookedSausagePizza());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Raws(Serial serial) : base(serial)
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