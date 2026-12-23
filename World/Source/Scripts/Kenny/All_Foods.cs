using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Foods : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Foods()
        {
            m_Opened = false;
            Name = "Foods";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new Apple { Amount = amount });
                DropItem(new ApplePie { Amount = amount });
                DropItem(new AwaseMisoSoup { Amount = amount });
                DropItem(new Bacon { Amount = amount });
                DropItem(new Banana { Amount = amount });
                DropItem(new Bananas { Amount = amount });
                DropItem(new BentoBox { Amount = amount });
                DropItem(new BreadLoaf { Amount = amount });
                DropItem(new Cabbage { Amount = amount });
                DropItem(new Cake { Amount = amount });
                DropItem(new Cantaloupe { Amount = amount });
                DropItem(new Carrot { Amount = amount });
                DropItem(new CheesePizza { Amount = amount });
                DropItem(new CheeseSlice { Amount = amount });
                DropItem(new CheeseWedge { Amount = amount });
                DropItem(new CheeseWheel { Amount = amount });
                DropItem(new ChickenLeg { Amount = amount });
                DropItem(new Coconut { Amount = amount });
                DropItem(new CookedBird { Amount = amount });
                DropItem(new Cookies { Amount = amount });
                DropItem(new Dates { Amount = amount });
                DropItem(new EarOfCorn { Amount = amount });
                DropItem(new FishSteak { Amount = amount });
                DropItem(new FrenchBread { Amount = amount });
                DropItem(new FriedEggs { Amount = amount });
                DropItem(new FruitBasket { Amount = amount });
                DropItem(new FruitPie { Amount = amount });
                DropItem(new Grapes { Amount = amount });
                DropItem(new GreenGourd { Amount = amount });
                DropItem(new GreenTea { Amount = amount });
                DropItem(new Ham { Amount = amount });
                DropItem(new HoneydewMelon { Amount = amount });
                DropItem(new LambLeg { Amount = amount });
                DropItem(new Lemon { Amount = amount });
                DropItem(new Lemons { Amount = amount });
                DropItem(new Lettuce { Amount = amount });
                DropItem(new Lime { Amount = amount });
                DropItem(new Limes { Amount = amount });
                DropItem(new MeatPie { Amount = amount });
                DropItem(new MisoSoup { Amount = amount });
                DropItem(new Muffins { Amount = amount });
                DropItem(new Onion { Amount = amount });
                DropItem(new OpenCoconut { Amount = amount });
                DropItem(new Peach { Amount = amount });
                DropItem(new PeachCobbler { Amount = amount });
                DropItem(new Pear { Amount = amount });
                DropItem(new PewterBowlOfCarrots { Amount = amount });
                DropItem(new PewterBowlOfCorn { Amount = amount });
                DropItem(new PewterBowlOfLettuce { Amount = amount });
                DropItem(new PewterBowlOfPeas { Amount = amount });
                DropItem(new Pumpkin { Amount = amount });
                DropItem(new PumpkinPie { Amount = amount });
                DropItem(new Quiche { Amount = amount });
                DropItem(new RedMisoSoup { Amount = amount });
                DropItem(new Ribs { Amount = amount });
                DropItem(new RoastPig { Amount = amount });
                DropItem(new Sausage { Amount = amount });
                DropItem(new SausagePizza { Amount = amount });
                DropItem(new SlabOfBacon { Amount = amount });
                DropItem(new SmallPumpkin { Amount = amount });
                DropItem(new SmallWatermelon { Amount = amount });
                DropItem(new SplitCoconut { Amount = amount });
                DropItem(new Squash { Amount = amount });
                DropItem(new SushiPlatter { Amount = amount });
                DropItem(new SushiRolls { Amount = amount });
                DropItem(new Turnip { Amount = amount });
                DropItem(new WasabiClumps { Amount = amount });
                DropItem(new Watermelon { Amount = amount });
                DropItem(new WhiteMisoSoup { Amount = amount });
                DropItem(new WoodenBowlOfCarrots { Amount = amount });
                DropItem(new WoodenBowlOfCorn { Amount = amount });
                DropItem(new WoodenBowlOfLettuce { Amount = amount });
                DropItem(new WoodenBowlOfPeas { Amount = amount });
                DropItem(new WoodenBowlOfStew { Amount = amount });
                DropItem(new WoodenBowlOfTomatoSoup { Amount = amount });
                DropItem(new YellowGourd { Amount = amount });


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Foods(Serial serial) : base(serial)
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