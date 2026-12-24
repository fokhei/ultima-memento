using System;
using Server;
using Server.Engines.Plants;
using Server.Items;

namespace Server.Items
{
    public class All_PotsAndPlants : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_PotsAndPlants()
        {
            m_Opened = false;
            Name = "Pots and Plants";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new DecoFlower());
                DropItem(new DecoFlower2());
                DropItem(new DecoGarlic());
                DropItem(new DecoGarlic2());
                DropItem(new DecoGarlicBulb());
                DropItem(new DecoGarlicBulb2());
                DropItem(new DecoGinseng());
                DropItem(new DecoGinseng2());
                DropItem(new DecoGinsengRoot());
                DropItem(new DecoGinsengRoot2());
                DropItem(new DecoMandrake());
                DropItem(new DecoMandrake2());
                DropItem(new DecoMandrake3());
                DropItem(new DecoMandrakeRoot());
                DropItem(new DecoMandrakeRoot2());
                DropItem(new DecoNightshade());
                DropItem(new DecoNightshade2());
                DropItem(new DecoNightshade3());
                DropItem(new DecoRock());
                DropItem(new DecoRock2());
                DropItem(new DecoRocks());
                DropItem(new DecoRocks2());
                DropItem(new DecoRoseOfTrinsic());
                DropItem(new DecoRoseOfTrinsic2());
                DropItem(new DecoRoseOfTrinsic3());
                DropItem(new DyingPlant());
                DropItem(new LargeDyingPlant());
                DropItem(new LargeEmptyPot());
                DropItem(new PottedCactus());
                DropItem(new PottedCactus1());
                DropItem(new PottedCactus2());
                DropItem(new PottedCactus3());
                DropItem(new PottedCactus4());
                DropItem(new PottedCactus5());
                DropItem(new PottedPlant());
                DropItem(new PottedPlant1());
                DropItem(new PottedPlant2());
                DropItem(new PottedTree());
                DropItem(new PottedTree1());
                DropItem(new RedPoinsettia());
                DropItem(new SmallEmptyPot());
                DropItem(new Vines());
                DropItem(new WhitePoinsettia());
                DropItem(new WhitePoinsettia());
                DropItem(new WreathAddon());

                DropItem(new RockArtifact());
                DropItem(new WhiteDriedFlowers());
                DropItem(new DriedHerbs());
                DropItem(new DriedOnions());
                DropItem(new GreenDriedFlowers());
                DropItem(new PlantBowl());
                DropItem(new PlantItem());
                DropItem(new Seed());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_PotsAndPlants(Serial serial) : base(serial)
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