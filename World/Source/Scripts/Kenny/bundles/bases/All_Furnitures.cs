using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Furnitures : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Furnitures()
        {
            m_Opened = false;
            Name = "Furnitures";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BambooChair());
                DropItem(new Easle());
                DropItem(new FancyWoodenChairCushion());
                DropItem(new FootStool());
                DropItem(new LargeTable());
                DropItem(new Nightstand());
                DropItem(new ShortMusicStand());
                DropItem(new Stool());
                DropItem(new TallMusicStand());
                DropItem(new Throne());
                DropItem(new WoodenBench());
                DropItem(new WoodenChair());
                DropItem(new WoodenChairCushion());
                DropItem(new WoodenThrone());
                DropItem(new WritingTable());
                DropItem(new YewWoodTable());

                DropItem(new halloween_ruined_bookcase());
                DropItem(new EvilItems());
                DropItem(new halloween_covered_chair());
                DropItem(new BrokenChair());
                DropItem(new NecromancerTable());
                DropItem(new ShojiScreen());
                DropItem(new BrokenArmoireDeed());
                DropItem(new BrokenChestOfDrawersDeed());
                DropItem(new BrokenBedDeed());
                DropItem(new BrokenVanityDeed());
                DropItem(new BrokenBookcaseDeed());
                DropItem(new BrokenFallenChairDeed());
                DropItem(new StandingBrokenChairDeed());
                DropItem(new BrokenCoveredChairDeed());
                DropItem(new BambooScreen());
                DropItem(new FancyWindChimes());
                DropItem(new WindChimes());
               
                DropItem(new Anvil());
                DropItem(new ColoredAnvil());
                DropItem(new RareAnvil());
                DropItem(new DwarvenForge());
                DropItem(new BigElvenChair());
                DropItem(new ElvenReadingChair());
                DropItem(new ElegantLowTable());
                DropItem(new OrnateElvenChair());
                DropItem(new PlainLowTable());
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Furnitures(Serial serial) : base(serial)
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