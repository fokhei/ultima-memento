using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Relics : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Relics()
        {
            m_Opened = false;
            Name = "Relics";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                // TODO: fix random graphicId
                DropItem(new DDRelicCoins());
                DropItem(new DDRelicClock1());
                DropItem(new DDRelicClock2());
                DropItem(new DDRelicClock3());
                DropItem(new DDRelicLight2());
                DropItem(new DDRelicLight1());
                DropItem(new DDRelicLight3());
                DropItem(new DDRelicVase());
                DropItem(new DDRelicPainting());
                DropItem(new DDRelicArts());
                DropItem(new DDRelicStatue());
                DropItem(new DDRelicRugAddonDeed());
                DropItem(new DDRelicWeapon());
                DropItem(new DDRelicArmor());
                DropItem(new DDRelicJewels());
                DropItem(new DDRelicInstrument());
                DropItem(new DDRelicScrolls());
                DropItem(new DDRelicCloth());
                DropItem(new DDRelicFur());
                DropItem(new DDRelicDrink());
                DropItem(new DDRelicReagent());
                DropItem(new DDRelicOrbs());
                DropItem(new DDRelicVase());
                DropItem(new DDRelicPainting());
                DropItem(new DDRelicArts());
                DropItem(new DDRelicStatue());
                DropItem(new DDRelicRugAddonDeed());
                DropItem(new DDRelicWeapon());
                DropItem(new DDRelicArmor());
                DropItem(new DDRelicJewels());
                DropItem(new DDRelicInstrument());
                DropItem(new DDRelicScrolls());
                DropItem(new DDRelicCloth());
                DropItem(new DDRelicFur());
                DropItem(new DDRelicDrink());
                DropItem(new DDRelicReagent());
                DropItem(new DDRelicOrbs());
                DropItem(new DDRelicVase());
                DropItem(new DDRelicPainting());
                DropItem(new DDRelicArts());
                DropItem(new DDRelicStatue());
                DropItem(new DDRelicRugAddonDeed());
                DropItem(new DDRelicWeapon());
                DropItem(new DDRelicArmor());
                DropItem(new DDRelicJewels());
                DropItem(new DDRelicInstrument());
                DropItem(new DDRelicScrolls());
                DropItem(new DDRelicCloth());
                DropItem(new DDRelicFur());
                DropItem(new DDRelicDrink());
                DropItem(new DDRelicReagent());
                DropItem(new DDRelicOrbs());
                DropItem(new DDRelicBearRugsAddonDeed());
                DropItem(new DDRelicLeather());
                DropItem(new DDRelicAlchemy());
                DropItem(new DDRelicBook());
                DropItem(new DDRelicBook());
                DropItem(new DDRelicBook());
                DropItem(new DDRelicTablet());
                DropItem(new DDRelicGem());
                DropItem(new DDRelicBanner());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Relics(Serial serial) : base(serial)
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