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

                int amount = 20;
                DropItem(new Bandage(amount));
                DropItem(new Bedroll());
                DropItem(new Blowpipe());
                DropItem(new CampersTent());
                DropItem(new CarpenterTools());
                DropItem(new Chainsaw());
                DropItem(new CulinarySet());
                DropItem(new DruidCauldron());
                DropItem(new DungeonMastersGuide());
                DropItem(new Dyes());
                DropItem(new DyeTub());
                DropItem(new FishingPole());
                DropItem(new FishingPole());
                DropItem(new FletcherTools());
                DropItem(new GlassblowingBook());
                DropItem(new GraveSpade());
                DropItem(new Hatchet());
                DropItem(new HousePlacementTool());
                DropItem(new InteriorDecorator());
                DropItem(new Kindling(amount));
                DropItem(new LeatherworkingTools());
                DropItem(new Lockpick(amount));
                DropItem(new MalletAndChisel());
                DropItem(new MapmakersPen());
                DropItem(new MasonryBook());
                DropItem(new Monocle());
                DropItem(new MonsterManual());
                DropItem(new MortarPestle());
                DropItem(new Pickaxe());
                DropItem(new PlayersHandbook());
                DropItem(new PolishBoneBrush());
                DropItem(new PortableSmelter());
                DropItem(new ProspectorsTool());
                DropItem(new SandMiningBook());
                DropItem(new ScalingTools());
                DropItem(new Scissors());
                DropItem(new ScribesPen());
                DropItem(new SewingKit());
                DropItem(new SkinningKnifeTool());
                DropItem(new SmallTent());
                DropItem(new SmithHammer());
                DropItem(new Spade());
                DropItem(new Spyglass());
                DropItem(new StoneMiningBook());
                DropItem(new TenFootPole());
                DropItem(new TinkerTools());
                DropItem(new TrapKit());
                DropItem(new UndertakerKit());
                DropItem(new WaxingPot());
                DropItem(new WeaponEngravingTool());
                DropItem(new WitchCauldron());
                DropItem(new WoodworkingTools());
                DropItem(new ArtifactManual());
                DropItem(new PandorasBox());
                DropItem(new SlaversNet());
                
                DropItem(new TaxidermyKit());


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