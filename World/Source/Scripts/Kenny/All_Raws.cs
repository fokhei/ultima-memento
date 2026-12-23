using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Raws : Bag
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
                int amount = 50;
                DropItem(new BrightlyColoredEggs{ Amount = amount});
                DropItem(new CakeMix{ Amount = amount});
                DropItem(new CookieMix{ Amount = amount});
                DropItem(new EasterEggs{ Amount = amount});
                DropItem(new Eggs{ Amount = amount});
                DropItem(new RawBird{ Amount = amount});
                DropItem(new RawChickenLeg{ Amount = amount});
                DropItem(new RawFishSteak{ Amount = amount});
                DropItem(new RawLambLeg{ Amount = amount});
                DropItem(new RawRibs{ Amount = amount});
                DropItem(new UnbakedApplePie{ Amount = amount});
                DropItem(new UnbakedFruitPie{ Amount = amount});
                DropItem(new UnbakedMeatPie{ Amount = amount});
                DropItem(new UnbakedPeachCobbler{ Amount = amount});
                DropItem(new UnbakedPumpkinPie{ Amount = amount});
                DropItem(new UnbakedQuiche{ Amount = amount});
                DropItem(new UncookedCheesePizza{ Amount = amount});
                DropItem(new UncookedSausagePizza{ Amount = amount});
            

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