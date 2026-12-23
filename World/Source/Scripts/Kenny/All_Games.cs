using System;
using Server;
using Server.Engines.Mahjong;
using Server.Items;

namespace Server.Items
{
    public class All_Games : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Games()
        {
            m_Opened = false;
            Name = "Games";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new Backgammon());
                DropItem(new CheckerBoard());
                DropItem(new Chessboard());
                DropItem(new Dices());
                DropItem(new MahjongGame());
                DropItem(new JokeBook());
                DropItem(new CEOBlackJack());
                DropItem(new TarotDeck());
                DropItem(new tarotpoker());
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Games(Serial serial) : base(serial)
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