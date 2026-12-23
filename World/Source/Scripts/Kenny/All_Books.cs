using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Books : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Books()
        {
            m_Opened = false;
            Name = "Books";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AlchemicalElixirs());
                DropItem(new BookDruidBrewing());
                DropItem(new BookOfPoisons());
                DropItem(new BookWitchBrewing());
                DropItem(new DDRelicBook());
                DropItem(new GoldenRangers());
                DropItem(new GolemManual());
                DropItem(new GygaxStatue());
                DropItem(new JokeBook());
                DropItem(new LargeHollowBook());
                DropItem(new LearnGraniteBook());
                DropItem(new LearnLeatherBook());
                DropItem(new LearnMetalBook());
                DropItem(new LearnMiscBook());
                DropItem(new LearnReagentsBook());
                DropItem(new LearnScalesBook());
                DropItem(new LearnStealingBook());
                DropItem(new LearnTailorBook());
                DropItem(new LearnTitles());
                DropItem(new LearnTraps());
                DropItem(new LearnWoodBook());
                DropItem(new LoreBook());
                DropItem(new MapRanger());
                DropItem(new MapWorld());
                DropItem(new PlaceMap());
                DropItem(new QuestTake());
                DropItem(new RuneJournal());
                DropItem(new ScrollClue());
                DropItem(new SmallHollowBook());
                DropItem(new SomeRandomNote());
                DropItem(new SwordsAndShackles());
                DropItem(new WorkShoppes());
                DropItem(new WritingBook());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Books(Serial serial) : base(serial)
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