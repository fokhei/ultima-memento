using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Books : BaseBundle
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
                DropItem(new BookBottleCity());
                DropItem(new BookDruidBrewing());
                DropItem(new BookGuideToAdventure());
                DropItem(new BookofDeadClue());
                DropItem(new BookOfPoisons());
                DropItem(new BookWitchBrewing());
                DropItem(new CBookElvesandOrks());
                DropItem(new CBookTheLostTribeofSosaria());
                DropItem(new CBookTombofDurmas());
                DropItem(new GoldenRangers());
                DropItem(new GolemManual());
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
                DropItem(new LillyBook());
                DropItem(new LoreBook());
                DropItem(new MagestykcClueBook());
                DropItem(new MuseumBook());     
                DropItem(new RuneJournal());
                DropItem(new ScrollClue());
                DropItem(new SwordsAndShackles());
                DropItem(new WeaponAbilityBook());
                DropItem(new WorkShoppes());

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