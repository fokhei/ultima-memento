using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Foods : ResourceBundle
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

                int amount = 3;
				DropItem(new PrizedFish());
				DropItem(new TrulyRareFish());
				DropItem(new WondrousFish());
                DropItem(new Apple { Amount = amount });
                DropItem(new ApplePie());
                DropItem(new AwaseMisoSoup());
                DropItem(new Bacon { Amount = amount });
                DropItem(new Banana { Amount = amount });
                DropItem(new Bananas { Amount = amount });
                DropItem(new BentoBox());
                DropItem(new BreadLoaf { Amount = amount });
                DropItem(new Cabbage { Amount = amount });
                DropItem(new Cake());
                DropItem(new Cantaloupe { Amount = amount });
                DropItem(new Carrot { Amount = amount });
                DropItem(new CheesePizza());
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
                DropItem(new FruitBasket());
                DropItem(new FruitPie());
                DropItem(new Grapes { Amount = amount });
                DropItem(new GreenGourd { Amount = amount });
                DropItem(new GreenTea());
                DropItem(new Ham { Amount = amount });
                DropItem(new HoneydewMelon { Amount = amount });
                DropItem(new LambLeg { Amount = amount });
                DropItem(new Lemon { Amount = amount });
                DropItem(new Lemons { Amount = amount });
                DropItem(new Lettuce { Amount = amount });
                DropItem(new Lime { Amount = amount });
                DropItem(new Limes { Amount = amount });
                DropItem(new MeatPie());
                DropItem(new MisoSoup());
                DropItem(new Muffins());
                DropItem(new Onion { Amount = amount });
                DropItem(new OpenCoconut { Amount = amount });
                DropItem(new Peach { Amount = amount });
                DropItem(new PeachCobbler());
                DropItem(new Pear { Amount = amount });
                DropItem(new PeculiarFish());
                DropItem(new PewterBowlOfCarrots());
                DropItem(new PewterBowlOfCorn());
                DropItem(new PewterBowlOfLettuce());
                DropItem(new PewterBowlOfPeas());
                DropItem(new Pumpkin { Amount = amount });
                DropItem(new PumpkinPie());
                DropItem(new Quiche { Amount = amount });
                DropItem(new RedMisoSoup());
                DropItem(new Ribs { Amount = amount });
                DropItem(new RoastPig { Amount = amount });
                DropItem(new Sausage { Amount = amount });
                DropItem(new SausagePizza());
                DropItem(new SlabOfBacon { Amount = amount });
                DropItem(new SmallPumpkin { Amount = amount });
                DropItem(new SmallWatermelon { Amount = amount });
                DropItem(new SplitCoconut { Amount = amount });
                DropItem(new Squash { Amount = amount });
                DropItem(new SushiPlatter { Amount = amount });
                DropItem(new SushiRolls());
                DropItem(new Turnip { Amount = amount });
                DropItem(new WasabiClumps());
                DropItem(new Watermelon { Amount = amount });
                DropItem(new WhiteMisoSoup());
                DropItem(new WoodenBowlOfCarrots());
                DropItem(new WoodenBowlOfCorn());
                DropItem(new WoodenBowlOfLettuce());
                DropItem(new WoodenBowlOfPeas());
                DropItem(new WoodenBowlOfStew());
                DropItem(new WoodenBowlOfTomatoSoup());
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