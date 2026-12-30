namespace Server.Items
{
    public class All_TrinketTalismans : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_TrinketTalismans()
        {
            m_Opened = false;
            Name = "TrinketTalismans";
        }


        protected TrinketTalisman CreateTirinketTailsman(int itemID)
        {
            var item = new TrinketTalisman();
            item.ItemID = itemID;
            item.Hue = 0;
            item.Name = "Trinket Tailsman";
            return item;
        }


       

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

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

        public All_TrinketTalismans(Serial serial) : base(serial)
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