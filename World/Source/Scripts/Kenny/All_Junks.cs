using System;
using Server;
using Server.Engines.Mahjong;
using Server.Items;

namespace Server.Items
{
    public class All_Junks : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Junks()
        {
            m_Opened = false;
            Name = "Junks";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                
                DropItem(new Cards());
                DropItem(new Cards2());
                DropItem(new Cards3());
                DropItem(new Cards4());
                DropItem(new DecoBlackmoor());
                DropItem(new DecoBloodspawn());
                DropItem(new DecoBrimstone());
                DropItem(new DecoCards5());
                DropItem(new DecoCrystalBall());
                DropItem(new DecoDragonsBlood());
                DropItem(new DecoDragonsBlood2());
                DropItem(new DecoEyeOfNewt());
                DropItem(new DecoMagicalCrystal());
                DropItem(new DecoObsidian());
                DropItem(new DecoPumice());
                DropItem(new DecoSpittoon());
                DropItem(new DecoWyrmsHeart());
                DropItem(new DirtPatch());
                DropItem(new EmptyToolKit());
                DropItem(new EmptyToolKit2());
                DropItem(new PaintsAndBrush());
                DropItem(new PlayingCards());
                DropItem(new PlayingCards2());
                        

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Junks(Serial serial) : base(serial)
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