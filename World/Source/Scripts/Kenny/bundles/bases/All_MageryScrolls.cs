using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_MageryScrolls : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_MageryScrolls()
        {
            m_Opened = false;
            Name = "MageryScrolls";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                 
                DropItem(new ClumsyScroll());
                DropItem(new CreateFoodScroll());
                DropItem(new FeeblemindScroll());
                DropItem(new HealScroll());
                DropItem(new MagicArrowScroll());
                DropItem(new NightSightScroll());
                DropItem(new ReactiveArmorScroll());
                DropItem(new WeakenScroll());
                DropItem(new AgilityScroll());
                DropItem(new CunningScroll());
                DropItem(new CureScroll());
                DropItem(new HarmScroll());
                DropItem(new MagicTrapScroll());
                DropItem(new MagicUnTrapScroll());
                DropItem(new ProtectionScroll());
                DropItem(new StrengthScroll());
                DropItem(new BlessScroll());
                DropItem(new FireballScroll());
                DropItem(new MagicLockScroll());
                DropItem(new PoisonScroll());
                DropItem(new TelekinisisScroll());
                DropItem(new TeleportScroll());
                DropItem(new UnlockScroll());
                DropItem(new WallOfStoneScroll());
                DropItem(new ArchCureScroll());
                DropItem(new ArchProtectionScroll());
                DropItem(new CurseScroll());
                DropItem(new FireFieldScroll());
                DropItem(new GreaterHealScroll());
                DropItem(new LightningScroll());
                DropItem(new ManaDrainScroll());
                DropItem(new RecallScroll());
                DropItem(new BladeSpiritsScroll());
                DropItem(new DispelFieldScroll());
                DropItem(new IncognitoScroll());
                DropItem(new MagicReflectScroll());
                DropItem(new MindBlastScroll());
                DropItem(new ParalyzeScroll());
                DropItem(new PoisonFieldScroll());
                DropItem(new SummonCreatureScroll());
                DropItem(new DispelScroll());
                DropItem(new EnergyBoltScroll());
                DropItem(new ExplosionScroll());
                DropItem(new InvisibilityScroll());
                DropItem(new MarkScroll());
                DropItem(new MassCurseScroll());
                DropItem(new ParalyzeFieldScroll());
                DropItem(new RevealScroll());
                DropItem(new ChainLightningScroll());
                DropItem(new EnergyFieldScroll());
                DropItem(new FlamestrikeScroll());
                DropItem(new GateTravelScroll());
                DropItem(new ManaVampireScroll());
                DropItem(new MassDispelScroll());
                DropItem(new MeteorSwarmScroll());
                DropItem(new PolymorphScroll());
                DropItem(new EarthquakeScroll());
                DropItem(new EnergyVortexScroll());
                DropItem(new ResurrectionScroll());
                DropItem(new SummonAirElementalScroll());
                DropItem(new SummonDaemonScroll());
                DropItem(new SummonEarthElementalScroll());
                DropItem(new SummonFireElementalScroll());
                DropItem(new SummonWaterElementalScroll());
 
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_MageryScrolls(Serial serial) : base(serial)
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