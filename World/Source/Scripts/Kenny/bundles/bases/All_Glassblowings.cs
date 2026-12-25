using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Glassblowings : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Glassblowings()
        {
            m_Opened = false;
            Name = "Glassblowings";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AniLargeVioletFlask());
                DropItem(new AniRedRibbedFlask());
                DropItem(new AniSmallBlueFlask());
                DropItem(new BlueBeaker());
                DropItem(new BlueCurvedFlask());
                DropItem(new CurvedFlask());
                DropItem(new EmptyCurvedFlaskE());
                DropItem(new EmptyCurvedFlaskW());
                DropItem(new EmptyJar());
                DropItem(new EmptyJars2());
                DropItem(new EmptyJars3());
                DropItem(new EmptyJars4());
                DropItem(new EmptyRibbedFlask());
                DropItem(new EmptyVial());
                DropItem(new EmptyVialsWRack());
                DropItem(new DecoFullJar());
                //DropItem(new FullJars2());
                DropItem(new DecoFullJars3());
                DropItem(new DecoFullJars4());
                DropItem(new FullVialsWRack());
                DropItem(new GreenBeaker());
                DropItem(new GreenBottle());
                DropItem(new GreenCurvedFlask());
                DropItem(new HalfEmptyJar());
                //DropItem(new HalfEmptyJars2());
                DropItem(new Hourglass());
                DropItem(new HourglassAni());
                DropItem(new LargeEmptyFlask());
                DropItem(new LargeFlask());
                DropItem(new LargeVioletFlask());
                DropItem(new LargeYellowFlask());
                DropItem(new LongFlask());
                DropItem(new LtBlueCurvedFlask());
                DropItem(new MediumFlask());
                DropItem(new RedBeaker());
                DropItem(new RedBottle());
                DropItem(new RedCurvedFlask());
                DropItem(new RedRibbedFlask());
                DropItem(new SmallBlueBottle());
                DropItem(new SmallBlueFlask());
                DropItem(new SmallBrownBottle());
                DropItem(new SmallEmptyFlask());
                DropItem(new SmallFlask());
                DropItem(new SmallGreenBottle());
                DropItem(new SmallGreenBottle2());
                DropItem(new SmallRedFlask());
                DropItem(new SmallVioletBottle());
                DropItem(new SmallYellowFlask());
                DropItem(new SpinningHourglass());
                DropItem(new TinyRedBottle());
                DropItem(new TinyYellowBottle());
                DropItem(new VioletRibbedFlask());
                //DropItem(new VioletStemmedBottle());
                DropItem(new YellowBeaker());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Glassblowings(Serial serial) : base(serial)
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