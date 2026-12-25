using System;
using Server;
using Server.Engines.Mahjong;
using Server.Items;

namespace Server.Items
{
    public class All_Games : BaseBundle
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
                DropItem(new CEOBlackJack());
                DropItem(new CheckerBoard());
                DropItem(new Chessboard());
                DropItem(new DecoDeckOfTarot());
                DropItem(new DecoDeckOfTarot2());
                DropItem(new DecoTarot());
                DropItem(new DecoTarot2());
                DropItem(new DecoTarot3());
                DropItem(new DecoTarot4());
                DropItem(new DecoTarot5());
                DropItem(new DecoTarot6());
                DropItem(new DecoTarot7());
                DropItem(new Dice10());
                DropItem(new Dice12());
                DropItem(new Dice20());
                DropItem(new Dice4());
                DropItem(new Dice6());
                DropItem(new Dice8());
                DropItem(new Dices());
                DropItem(new JokeBook());
                DropItem(new MahjongGame());
                DropItem(new PuzzleCube());
                DropItem(new TarotDeck());
                DropItem(new tarotpoker());
                DropItem(new EverlastingLoaf());
                DropItem(new EverlastingBottle());
                DropItem(new LiarsDice());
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