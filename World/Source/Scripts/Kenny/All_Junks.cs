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

                DropItem(new Axle());
                DropItem(new AxleGears());
                DropItem(new Backgammon());
                DropItem(new Basket());
                DropItem(new Beeswax());
                DropItem(new Brazier());
                DropItem(new BrazierTall());
                DropItem(new Candle());
                DropItem(new CandleLarge());
                DropItem(new CandleLong());
                DropItem(new CandleShort());
                DropItem(new CandleSkull());
                DropItem(new CeramicMug());
                DropItem(new CheckerBoard());
                DropItem(new Chessboard());
                DropItem(new ClockFrame());
                DropItem(new ClockParts());
                DropItem(new ColoredWallTorch());
                DropItem(new Dices());
                DropItem(new Fork());
                DropItem(new ForkLeft());
                DropItem(new ForkRight());
                DropItem(new Gears());
                DropItem(new GlassMug());
                DropItem(new Goblet());
                DropItem(new Knife());
                DropItem(new KnifeLeft());
                DropItem(new KnifeRight());
                DropItem(new MahjongGame());
                DropItem(new MetalBox());
                DropItem(new OilCloth());
                DropItem(new PewterMug());
                DropItem(new Pillows());
                DropItem(new Pitcher());
                DropItem(new Plate());
                DropItem(new Pouch());
                DropItem(new RustyJunk());
                DropItem(new Scales());
                DropItem(new SextantParts());
                DropItem(new SkullMug());
                DropItem(new Spoon());
                DropItem(new SpoonLeft());
                DropItem(new SpoonRight());
                DropItem(new Springs());
                DropItem(new TarotDeck());
                DropItem(new tarotpoker());
                DropItem(new WallTorch());
                DropItem(new WritingBook());
            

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