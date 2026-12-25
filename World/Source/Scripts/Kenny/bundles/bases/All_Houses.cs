using System;
using Server;
using Server.Items;
using Server.Multis.Deeds;

namespace Server.Items
{
    public class All_Houses : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Houses()
        {
            m_Opened = false;
            Name = "Houses";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new BrickHouseDeed());
                DropItem(new CastleDeed());
                DropItem(new FieldStoneHouseDeed());
                DropItem(new KeepDeed());
                DropItem(new LargeMarbleDeed());
                DropItem(new LargePatioDeed());
                DropItem(new LogCabinDeed());
                DropItem(new MarbleWorkshopDeed());
                DropItem(new SandstonePatioDeed());
                DropItem(new SmallBrickHouseDeed());
                DropItem(new SmallTowerDeed());
                DropItem(new StonePlasterHouseDeed());
                DropItem(new StoneWorkshopDeed());
                DropItem(new ThatchedRoofCottageDeed());
                DropItem(new TowerDeed());
                DropItem(new TwoStoryStonePlasterHouseDeed());
                DropItem(new TwoStoryWoodPlasterHouseDeed());
                DropItem(new VillaDeed());
                DropItem(new WoodHouseDeed());
                DropItem(new WoodPlasterHouseDeed());
                DropItem(new HousePlacementTool());
                DropItem(new InteriorDecorator());

                DropItem(new BarkeepContract());


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Houses(Serial serial) : base(serial)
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