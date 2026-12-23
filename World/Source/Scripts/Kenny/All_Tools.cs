using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Tools : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Tools()
        {
            m_Opened = false;
            Name = "Tools";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new Pickaxe());
                DropItem(new Scissors());
                DropItem(new Dyes());
                DropItem(new DyeTub());
                DropItem(new FletcherTools());
                DropItem(new Spade());
                DropItem(new MapmakersPen());
                DropItem(new MortarPestle());
                DropItem(new FishingPole());
                DropItem(new CarpenterTools());
                DropItem(new ScribesPen());
                DropItem(new LeatherworkingTools());
                DropItem(new UndertakerKit());
                DropItem(new CulinarySet());
                DropItem(new TinkerTools());
                DropItem(new SewingKit());
                DropItem(new ScalingTools());
                DropItem(new SmithHammer());
                DropItem(new GraveSpade());
                DropItem(new DruidCauldron());
                DropItem(new WitchCauldron());
                DropItem(new Hatchet());
                DropItem(new InteriorDecorator());
                DropItem(new HousePlacementTool());
                DropItem(new PolishBoneBrush());
                DropItem(new WoodworkingTools());
                DropItem(new Monocle());
                DropItem(new WaxingPot());
                DropItem(new SkinningKnifeTool());
                DropItem(new Blowpipe());
                DropItem(new MalletAndChisel());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Tools(Serial serial) : base(serial)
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