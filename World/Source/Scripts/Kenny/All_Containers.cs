using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Containers : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Containers()
        {
            m_Opened = false;
            Name = "Containers";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AdventurerCrate());
                DropItem(new AlchemistPouch());
                DropItem(new AlchemyCrate());
                DropItem(new AlchemyPouch());
                DropItem(new Armoire());
                DropItem(new ArmsBarrel());
                DropItem(new ArmsCrate());
                DropItem(new Backpack());
                DropItem(new BackpackArtifact());
                DropItem(new Bag());
                DropItem(new BagOfHolding());
                DropItem(new BakerCrate());
                DropItem(new Barrel());
                DropItem(new BasicShelf());
                DropItem(new Basket());
                DropItem(new BeekeeperCrate());
                DropItem(new BigBag());
                DropItem(new BlacksmithCrate());
                DropItem(new BoneContainer()); 
                DropItem(new BowyerCrate());
                DropItem(new ButcherCrate());
                DropItem(new CarpenterCrate());
                DropItem(new CherryArmoire());
                DropItem(new ColoredShelf1());
                DropItem(new ColoredShelf2());
                DropItem(new ColoredShelf3());
                DropItem(new ColoredShelf4());
                DropItem(new ColoredShelf5());
                DropItem(new ColoredShelf6());
                DropItem(new ColoredShelf7());
                DropItem(new ColoredShelf8());
                DropItem(new ColoredShelfA());
                DropItem(new ColoredShelfB());
                DropItem(new ColoredShelfC());
                DropItem(new ColoredShelfD());
                DropItem(new ColoredShelfE());
                DropItem(new ColoredShelfF());
                DropItem(new ColoredShelfG());
                DropItem(new ColoredShelfH());
                DropItem(new ColoredShelfI());
                DropItem(new ColoredShelfJ());
                DropItem(new ColoredShelfK());
                DropItem(new ColoredShelfL());
                DropItem(new ColoredShelfM());
                DropItem(new ColoredShelfN());
                DropItem(new ColoredShelfO());
                DropItem(new ColoredShelfP());
                DropItem(new ColoredShelfQ());
                DropItem(new ColoredShelfR());
                DropItem(new ColoredShelfS());
                DropItem(new ColoredShelfT());
                DropItem(new ColoredShelfU());
                DropItem(new ColoredShelfV());
                DropItem(new ColoredShelfW());
                DropItem(new ColoredShelfX());
                DropItem(new ColoredShelfY());
                DropItem(new ColoredShelfZ());
                DropItem(new CorpseChest());
                DropItem(new Drawer());
                DropItem(new DruidPouch());
                DropItem(new ElegantArmoire());
                DropItem(new EmptyBookcase());
                DropItem(new EnormousBag());
                DropItem(new FancyArmoire());
                DropItem(new FancyDrawer());
                DropItem(new FancyStoneChest());
                DropItem(new FinishedWoodenChest());
                DropItem(new FletcherCrate());
                DropItem(new FullBookcase());
                DropItem(new GiantBag());
                DropItem(new GiftBox());
                DropItem(new GiftBoxAngel());
                DropItem(new GiftBoxCube());
                DropItem(new GiftBoxCylinder());
                DropItem(new GiftBoxOctogon());
                DropItem(new GiftBoxRectangle());
                DropItem(new GildedStoneChest());
                DropItem(new GildedWoodenChest());
                DropItem(new GraveChest());
                DropItem(new HalloweenBag());
                DropItem(new HazardCrate());
                DropItem(new HealerCrate());
                DropItem(new HugeCrate());
                DropItem(new IronSafe());
                DropItem(new JewelerCrate());
                DropItem(new Keg());
                DropItem(new LargeBackpack());
                DropItem(new LargeBag());
                DropItem(new LargeBagBall());
                DropItem(new LargeBagofHolding());
                DropItem(new LargeCrate());
                DropItem(new LargeCrate());
                DropItem(new LargeHollowBook());
                DropItem(new LargeSack()); 
                DropItem(new LibrarianCrate());
                DropItem(new Mailbox());
                DropItem(new MapleArmoire());
                DropItem(new MediumBagofHolding());
                DropItem(new MediumCrate());
                DropItem(new MetalBox());
                DropItem(new MetalChest());
                DropItem(new MetalGoldenChest());
                DropItem(new MetalSafe());
                DropItem(new MetalVault());
                DropItem(new MovingBox());
                DropItem(new MusicianCrate());
                DropItem(new NecromancerBarrel());
                DropItem(new NecromancerCrate());
                DropItem(new NewArmorShelfA());
                DropItem(new NewArmorShelfB());
                DropItem(new NewArmorShelfC());
                DropItem(new NewArmorShelfD());
                DropItem(new NewArmorShelfE());
                DropItem(new NewBakerShelfA());
                DropItem(new NewBakerShelfB());
                DropItem(new NewBakerShelfC());
                DropItem(new NewBakerShelfD());
                DropItem(new NewBakerShelfE());
                DropItem(new NewBakerShelfF());
                DropItem(new NewBakerShelfG());
                DropItem(new NewBlacksmithShelfA());
                DropItem(new NewBlacksmithShelfB());
                DropItem(new NewBlacksmithShelfC());
                DropItem(new NewBlacksmithShelfD());
                DropItem(new NewBlacksmithShelfE());
                DropItem(new NewBookShelfA());
                DropItem(new NewBookShelfB());
                DropItem(new NewBookShelfC());
                DropItem(new NewBookShelfD());
                DropItem(new NewBookShelfE());
                DropItem(new NewBookShelfF());
                DropItem(new NewBookShelfG());
                DropItem(new NewBookShelfH());
                DropItem(new NewBookShelfI());
                DropItem(new NewBookShelfJ());
                DropItem(new NewBookShelfK());
                DropItem(new NewBookShelfL());
                DropItem(new NewBookShelfM());
                DropItem(new NewBowyerShelfA());
                DropItem(new NewBowyerShelfB());
                DropItem(new NewBowyerShelfC());
                DropItem(new NewBowyerShelfD());
                DropItem(new NewCarpenterShelfA());
                DropItem(new NewCarpenterShelfB());
                DropItem(new NewCarpenterShelfC());
                DropItem(new NewClothShelfA());
                DropItem(new NewClothShelfB());
                DropItem(new NewClothShelfC());
                DropItem(new NewClothShelfD());
                DropItem(new NewClothShelfE());
                DropItem(new NewClothShelfF());
                DropItem(new NewClothShelfG());
                DropItem(new NewClothShelfH());
                DropItem(new NewDarkBookShelfA());
                DropItem(new NewDarkBookShelfB());
                DropItem(new NewDarkShelf());
                DropItem(new NewDrinkShelfA());
                DropItem(new NewDrinkShelfB());
                DropItem(new NewDrinkShelfC());
                DropItem(new NewDrinkShelfD());
                DropItem(new NewDrinkShelfE());
                DropItem(new NewHelmShelf());
                DropItem(new NewHunterShelf());
                DropItem(new NewKitchenShelfA());
                DropItem(new NewKitchenShelfB());
                DropItem(new NewOldBookShelf());
                DropItem(new NewPotionShelf());
                DropItem(new NewRuinedBookShelf());
                DropItem(new NewShelfA());
                DropItem(new NewShelfB());
                DropItem(new NewShelfC());
                DropItem(new NewShelfD());
                DropItem(new NewShelfE());
                DropItem(new NewShelfF());
                DropItem(new NewShelfG());
                DropItem(new NewShelfH());
                DropItem(new NewShoeShelfA());
                DropItem(new NewShoeShelfB());
                DropItem(new NewShoeShelfC());
                DropItem(new NewShoeShelfD());
                DropItem(new NewSorcererShelfA());
                DropItem(new NewSorcererShelfB());
                DropItem(new NewSorcererShelfC());
                DropItem(new NewSorcererShelfD());
                DropItem(new NewSupplyShelfA());
                DropItem(new NewSupplyShelfB());
                DropItem(new NewSupplyShelfC());
                DropItem(new NewTailorShelfA());
                DropItem(new NewTailorShelfB());
                DropItem(new NewTailorShelfC());
                DropItem(new NewTailorShelfD());
                DropItem(new NewTannerShelfA());
                DropItem(new NewTannerShelfB());
                DropItem(new NewTavernShelfC());
                DropItem(new NewTavernShelfD());
                DropItem(new NewTavernShelfE());
                DropItem(new NewTavernShelfF());
                DropItem(new NewTinkerShelfA());
                DropItem(new NewTinkerShelfB());
                DropItem(new NewTinkerShelfC());
                DropItem(new NewTortureShelf());
                DropItem(new NewWizardShelfA());
                DropItem(new NewWizardShelfB());
                DropItem(new NewWizardShelfC());
                DropItem(new NewWizardShelfD());
                DropItem(new NewWizardShelfE());
                DropItem(new NewWizardShelfF());
                DropItem(new OrientBasket1());
                DropItem(new OrientBasket2());
                DropItem(new OrientBasket3());
                DropItem(new OrientBasket4());
                DropItem(new OrientBasket5());
                DropItem(new OrnateWoodenChest());
                DropItem(new PicnicBasket());
                DropItem(new PlainWoodenChest());
                DropItem(new Pouch());
                DropItem(new ProvisionerCrate());
                DropItem(new RedArmoire());
                DropItem(new RockUrn());
                DropItem(new RockVase());
                DropItem(new RuggedBackpack());
                DropItem(new RustyChest());
                DropItem(new SackOfHolding());
                DropItem(new SailorCrate());
                DropItem(new SailorShelf());
                DropItem(new ShortCabinet());
                DropItem(new SilverChest());
                DropItem(new SkullChest());
                DropItem(new SmallBagBall());
                DropItem(new SmallBagofHolding());
                DropItem(new SmallCrate());
                DropItem(new SmallHollowBook());
                DropItem(new SpaceChest());
                DropItem(new SpaceCrate());
                DropItem(new StableCrate());
                DropItem(new StoneCasket());
                DropItem(new StoneChest());
                DropItem(new StoneCoffer());
                DropItem(new StoneCoffin());
                DropItem(new StoneOrnateTallVase());
                DropItem(new StoneOrnateUrn());
                DropItem(new StoneStrongbox());
                DropItem(new StrongBackpack());
                DropItem(new SunkenChest());
                DropItem(new SupplyCrate());
                DropItem(new TailorCrate());
                DropItem(new TallCabinet());
                DropItem(new TavernCrate());
                DropItem(new TinkerCrate());
                DropItem(new TrashBarrel());
                DropItem(new TreasureCrate());
                DropItem(new VirtueStoneChest());
                DropItem(new WitchPouch());
                DropItem(new WizardryCrate());
                DropItem(new WoodenBox());
                DropItem(new WoodenCasket());
                DropItem(new WoodenChest());
                DropItem(new WoodenCoffin());
                DropItem(new WoodenFootLocker());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Containers(Serial serial) : base(serial)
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