using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Clothings : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Clothings()
        {
            m_Opened = false;
            Name = "Clothings";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new ArchmageRobe());
                DropItem(new AssassinRobe());
                DropItem(new Bandana());
                DropItem(new Bandana());
                DropItem(new BarbarianBoots());
                DropItem(new BeggarVest());
                DropItem(new Belt());
                DropItem(new BodySash());
                DropItem(new Bonnet());
                DropItem(new Boots());
                DropItem(new Cap());
                DropItem(new ChaosRobe());
                DropItem(new Cloak());
                DropItem(new ClothCowl());
                DropItem(new ClothHood());
                DropItem(new ClothingBlessDeed());
                DropItem(new ClothNinjaHood());
                DropItem(new ClothNinjaJacket());
                DropItem(new CultistRobe());
                DropItem(new DeadMask());
                DropItem(new DeathRobe());
                DropItem(new DeathShroud());
                DropItem(new DemonWings());
                DropItem(new Doublet());
                DropItem(new DragonRobe());
                DropItem(new DupreSuit());
                DropItem(new ElegantRobe());
                DropItem(new ElvenBoots());
                DropItem(new ExquisiteRobe());
                DropItem(new FancyDress());
                DropItem(new FancyHood());
                DropItem(new FancyRobe());
                DropItem(new FancyShirt());
                DropItem(new FeatheredHat());
                DropItem(new FemaleKimono());
                DropItem(new FloppyHat());
                DropItem(new FoolsCoat());
                DropItem(new FormalCoat());
                DropItem(new FormalRobe());
                DropItem(new FormalShirt());
                DropItem(new FullApron());
                DropItem(new GildedDarkRobe());
                DropItem(new GildedDress());
                DropItem(new GildedLightRobe());
                DropItem(new GildedRobe());
                DropItem(new Hakama());
                DropItem(new HakamaShita());
                DropItem(new HalfApron());
                DropItem(new HikingBoots());
                DropItem(new HoodedMantle());
                DropItem(new HornedTribalMask());
                DropItem(new JesterGarb());
                DropItem(new JesterHat());
                DropItem(new JesterShoes());
                DropItem(new JesterSuit());
                DropItem(new JinBaori());
                DropItem(new JokerHat());
                DropItem(new JokerRobe());
                DropItem(new Kamishimo());
                DropItem(new Kasa());
                DropItem(new Kilt());
                DropItem(new LeatherNinjaBelt());
                DropItem(new LevelElvenPants());
                DropItem(new LevelFurSarong());
                DropItem(new LoinCloth());
                DropItem(new LongPants());
                DropItem(new LordBlackthorneSuit());
                DropItem(new LordBritishSuit());
                DropItem(new MagicWizardsHat());
                DropItem(new MagistrateRobe());
                DropItem(new MaleKimono());
                DropItem(new NecromancerRobe());
                DropItem(new NinjaTabi());
                DropItem(new Obi());
                DropItem(new OrnateRobe());
                DropItem(new PirateCoat());
                DropItem(new PirateHat());
                DropItem(new PiratePants());
                DropItem(new PlainDress());
                DropItem(new PriestRobe());
                DropItem(new ProphetRobe());
                DropItem(new ReaperCowl());
                DropItem(new ReaperHood());
                DropItem(new Robe());
                DropItem(new RoyalCape());
                DropItem(new RoyalCoat());
                DropItem(new RoyalLoinCloth());
                DropItem(new RoyalLongSkirt());
                DropItem(new RoyalRobe());
                DropItem(new RoyalShirt());
                DropItem(new RoyalVest());
                DropItem(new RusticShirt());
                DropItem(new RusticVest());
                DropItem(new SageRobe());
                DropItem(new SailorPants());
                DropItem(new SamuraiTabi());
                DropItem(new Sandals());
                DropItem(new SavageMask());
                DropItem(new ScholarRobe());
                DropItem(new Shirt());
                DropItem(new Shoes());
                DropItem(new ShortPants());
                DropItem(new Skirt());
                DropItem(new SkullCap());
                DropItem(new SorcererRobe());
                DropItem(new SpiderRobe());
                DropItem(new SquireShirt());
                DropItem(new StrawHat());
                DropItem(new Surcoat());
                DropItem(new TallStrawHat());
                DropItem(new TattsukeHakama());
                DropItem(new ThighBoots());
                DropItem(new TribalMask());
                DropItem(new TricorneHat());
                DropItem(new Tunic());
                DropItem(new VagabondRobe());
                DropItem(new VampireRobe());
                DropItem(new Waraji());
                DropItem(new WideBrimHat());
                DropItem(new WitchHat());
                DropItem(new WizardHood());
                DropItem(new WizardsHat());
                DropItem(new WizardShirt());

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Clothings(Serial serial) : base(serial)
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