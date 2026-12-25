using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_SeaArtifacts : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_SeaArtifacts()
        {
            m_Opened = false;
            Name = "Sea Artifacts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AdmiralsHeartyRum());
                DropItem(new ShipModelOfTheHMSCape());
                DropItem(new SeahorseStatuette());
                DropItem(new GhostShipAnchor());
                DropItem(new AquariumEastAddonDeed());
                DropItem(new LightHouseAddonDeed());
                DropItem(new MarlinEastAddonDeed());
                DropItem(new MarlinSouthAddonDeed());
                DropItem(new DolphinSouthSmallAddonDeed());
                DropItem(new SkullEastLargeAddonDeed());
                DropItem(new SkullEastSmallAddonDeed());
                DropItem(new SkullSouthLargeAddonDeed());
                DropItem(new SkullSouthSmallAddonDeed());
                DropItem(new DolphinSouthLargeAddonDeed());
                DropItem(new DolphinEastLargeAddonDeed());
                DropItem(new AquariumSouthAddonDeed());
                DropItem(new DolphinEastSmallAddonDeed());


                int[] seashellItemIds = new int[]
                {
                    0xFC4, 0xFC5, 0xFC6, 0xFC7, 0xFC8, 0xFC9, 0xFCA, 0xFCB
                };
                foreach (var itemId in seashellItemIds)
                {
                    var item = new SeaShell();
                    item.ItemID = itemId;
                    item.Hue = 0;
                    DropItem(item);
                }


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_SeaArtifacts(Serial serial) : base(serial)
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