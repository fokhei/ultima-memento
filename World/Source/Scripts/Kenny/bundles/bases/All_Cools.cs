using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Cools : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Cools()
        {
            m_Opened = false;
            Name = "Cools";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {
                int amount = 20;

                DropItem(new ArtifactManual());
                DropItem(new BagOfSending());
                DropItem(new BallOfSummoning());
                DropItem(new Chainsaw());
                DropItem(new DungeonMastersGuide());
                DropItem(new GlassblowingBook());
                DropItem(new MagicSkeltonsKey());
                DropItem(new MagicSkeltonsKey());
                DropItem(new MalletStake());
                DropItem(new MasterSkeletonsKey());
                DropItem(new MonsterManual());
                DropItem(new MoonStone());
                DropItem(new PandorasBox());
                DropItem(new PlayersHandbook());
                DropItem(new PortableSmelter());
                DropItem(new PowderOfTemperament());
                DropItem(new PowderOfTranslocation{Amount = amount});
                DropItem(new RepairDeed());
                DropItem(new SandMiningBook());
                DropItem(new SkeletonsKey());
                DropItem(new SlaversNet());
                DropItem(new StoneMiningBook());
                DropItem(new TaxidermyKit());
                DropItem(new WeaponEngravingTool());

                DropItem(new PowerScroll(SkillName.Alchemy, 105));
                DropItem(new ScrollofTranscendence(SkillName.Alchemy, 0.1));
                DropItem(new SoulStone());


                DropItem(new DenseSharpeningStone());
                DropItem(new DenseWeightingStone());
                DropItem(new HeavySharpeningStone());
                DropItem(new HeavyWeightingStone());
                DropItem(new RoughSharpeningStone());
                DropItem(new RoughWeightingStone());
                DropItem(new ElementalSharpeningStone());
                DropItem(new ElementalWeightingStone());
                DropItem(new ConsecratedSharpeningStone());
                DropItem(new ConsecratedWeightingStone());
                DropItem(new GemOfSeeing());
                DropItem(new DenseBowString());
                DropItem(new HeavyBowString());
                DropItem(new RoughBowString());
                DropItem(new ElementalBowString());
                DropItem(new SlayerDeed{ Amount = amount });
                DropItem(new MasonryBook());
                DropItem(new ConsecratedBowString());
                DropItem(new CrystallineJar());
                DropItem(new LuckyHorseShoes());
                DropItem(new MountingBase());
                DropItem(new TrophyBase());
                DropItem(new ArboristTool());
                DropItem(new FirstAidKit());
                DropItem(new DuctTape());
                DropItem(new WeaponRenamingTool());
               


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Cools(Serial serial) : base(serial)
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