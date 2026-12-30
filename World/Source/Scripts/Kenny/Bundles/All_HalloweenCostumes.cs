namespace Server.Items
{
    public class All_HalloweenCostumes : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_HalloweenCostumes()
        {
            m_Opened = false;
            Name = "HalloweenCostumes";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

               for (int i = 0; i <=25; i++) {
                HalloweenCostume costume = new HalloweenCostume((HalloweenCostumeType)i);
                DropItem(costume);
               }
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_HalloweenCostumes(Serial serial) : base(serial)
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