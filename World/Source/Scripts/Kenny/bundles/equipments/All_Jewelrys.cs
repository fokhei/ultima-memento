using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Jewelrys : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Jewelrys()
        {
            m_Opened = false;
            Name = "Jewelrys";
        }


        protected TrinketTalisman CreateTirinketTailsman(int itemID)
        {
            var item = new TrinketTalisman();
            item.ItemID = itemID;
            item.Hue = 0;
            item.Name = "Trinket Tailsman";
            return item;
        }


        protected GemType[] GetGemTypes()
        {
            return new GemType[]
            {
                GemType.Amber,
                GemType.Amethyst,
                GemType.Citrine,
                GemType.Diamond,
                GemType.Emerald,
                GemType.None,
                GemType.Pearl,
                GemType.Ruby,
                GemType.Sapphire,
                GemType.StarSapphire,
                GemType.Tourmaline
            };
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new TrinketCandle{Hue = 0});
                DropItem(new TrinketTorch{Hue = 0});
                DropItem(new TrinketLantern{Hue = 0});

                foreach (var gemType in GetGemTypes())
                 {
                    DropItem(new JewelryRing { GemType = gemType });
                    DropItem(new JewelryNecklace { GemType = gemType });
                    DropItem(new JewelryEarrings { GemType = gemType });
                    DropItem(new JewelryBracelet { GemType = gemType });
                    DropItem(new JewelryCirclet { GemType = gemType });
                }
                
                for (var i= 11390; i<= 11422; i++) {
                    DropItem(CreateTirinketTailsman(i));
                }
                for (var i = 12120; i <= 12123; i++)
                {
                    DropItem(CreateTirinketTailsman(i));
                }
                for (var i = 19726; i <= 19734; i++)
                {
                    DropItem(CreateTirinketTailsman(i));
                }
                for (var i = 20431; i <= 20435; i++)
                {
                    DropItem(CreateTirinketTailsman(i));
                }
                
                DropItem(new BraceletOfBinding());
                
                m_Opened = true;
            }
                
            base.Open(from);
        }

        public All_Jewelrys(Serial serial) : base(serial)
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