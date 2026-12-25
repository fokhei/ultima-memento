using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Tools : BaseBundle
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

                int amount = 20;
                
                DropItem(new Arrow(amount));
                DropItem(new Bandage(amount));
                DropItem(new Bedroll());
                DropItem(new Blowpipe());
                DropItem(new Board{Amount = amount});
                DropItem(new Bolt(amount));
                DropItem(new CampersTent());
                DropItem(new CarpenterTools());
                DropItem(new CulinarySet());
                DropItem(new DruidCauldron());
                DropItem(new FishingPole());
                DropItem(new FletcherTools());
                DropItem(new GraveSpade());
                DropItem(new Hatchet());
                DropItem(new IronIngot(amount));
                DropItem(new Kindling(amount));
                DropItem(new LeatherworkingTools());
                DropItem(new Lockpick(amount));
                DropItem(new MalletAndChisel());
                DropItem(new MapmakersPen());
                DropItem(new MasonryBook());
                DropItem(new Monocle());
                DropItem(new MortarPestle());
                DropItem(new Pickaxe());
                DropItem(new PolishBoneBrush());
                DropItem(new ProspectorsTool());
                DropItem(new ScalingTools());
                DropItem(new Scissors());
                DropItem(new ScribesPen());
                DropItem(new SewingKit());
                DropItem(new SkinningKnifeTool());
                DropItem(new SmallTent());
                DropItem(new SmithHammer());
                DropItem(new SmokeBomb{Amount = amount});
                DropItem(new Spade());
                DropItem(new Spyglass());
                DropItem(new TenFootPole());
                DropItem(new TinkerTools());
                DropItem(new TrapKit());
                DropItem(new UndertakerKit());
                DropItem(new WaxingPot());
                DropItem(new WitchCauldron());
                DropItem(new WoodworkingTools());
                DropItem(new TomeOfWands());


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