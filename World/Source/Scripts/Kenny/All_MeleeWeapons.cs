using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_MeleeWeapons : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_MeleeWeapons()
        {
            m_Opened = false;
            Name = "MeleeWeapons";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AssassinSpike());
                DropItem(new Axe());
                DropItem(new Bardiche());
                DropItem(new BattleAxe());
                DropItem(new BlackStaff());
                DropItem(new BladedStaff());
                DropItem(new Bokuto());
                DropItem(new BoneHarvester());
                DropItem(new Broadsword());
                DropItem(new ButcherKnife());
                DropItem(new Claymore());
                DropItem(new Cleaver());
                DropItem(new Club());
                DropItem(new CrescentBlade());
                DropItem(new Cutlass());
                DropItem(new Dagger());
                DropItem(new Daisho());
                DropItem(new DiamondMace());
                DropItem(new DoubleAxe());
                DropItem(new DoubleBladedStaff());
                DropItem(new ElvenMachete());
                DropItem(new ElvenSpellblade());
                DropItem(new ExecutionersAxe());
                DropItem(new GnarledStaff());
                DropItem(new Halberd());
                DropItem(new HammerPick());
                DropItem(new Hammers());
                DropItem(new Harpoon());
                DropItem(new Hatchet());
                DropItem(new Kama());
                DropItem(new Katana());
                DropItem(new Kryss());
                DropItem(new Lajatang());
                DropItem(new Lance());
                DropItem(new LargeBattleAxe());
                DropItem(new LargeKnife());
                DropItem(new Leafblade());
                DropItem(new Longsword());
                DropItem(new Mace());
                DropItem(new Maul());
                DropItem(new NoDachi());
                DropItem(new Nunchaku());
                DropItem(new OrnateAxe());
                DropItem(new Pike());
                DropItem(new Pitchfork());
                DropItem(new PugilistGlove());
                DropItem(new QuarterStaff());
                DropItem(new RadiantScimitar());
                DropItem(new RepeatingCrossbow());
                DropItem(new RoyalSword());
                DropItem(new RuneBlade());
                DropItem(new Sai());
                DropItem(new Scepter());
                DropItem(new Scimitar());
                DropItem(new Scythe());
                DropItem(new ShepherdsCrook());
                DropItem(new ShortSpear());
                DropItem(new ShortSword());
                DropItem(new Spear());
                DropItem(new SpikedClub());
                DropItem(new Tekagi());
                DropItem(new Tessen());
                DropItem(new Tetsubo());
                DropItem(new TwoHandedAxe());
                DropItem(new VikingSword());
                DropItem(new Wakizashi());
                DropItem(new WarAxe());
                DropItem(new WarCleaver());
                DropItem(new WarFork());
                DropItem(new WarHammer());
                DropItem(new WarMace());
                DropItem(new Whips());
                DropItem(new WildStaff());
                DropItem(new WizardStaff());
                DropItem(new WizardStick());
                DropItem(new WizardWand());
                DropItem(new LightSword());
                DropItem(new DoubleLaserSword());
                DropItem(new Pickaxe());
                DropItem(new TribalSpear());
                DropItem(new GlacialStaff());
                DropItem(new ThinLongsword());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_MeleeWeapons(Serial serial) : base(serial)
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