using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Armors : EquipmentBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Armors()
        {
           
            m_Opened = false;
            Name = "Armors";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new Bascinet());
                DropItem(new BearCap());
                DropItem(new BoneArms());
                DropItem(new BoneChest());
                DropItem(new BoneGloves());
                DropItem(new BoneHelm());
                DropItem(new BoneLegs());
                DropItem(new BoneSkirt());
                DropItem(new ChainChest());
                DropItem(new ChainCoif());
                DropItem(new ChainHatsuburi());
                DropItem(new ChainLegs());
                DropItem(new ChainSkirt());
                DropItem(new CloseHelm());
                DropItem(new DecorativePlateKabuto());
                DropItem(new DeerCap());
                DropItem(new DragonChest());
                DropItem(new DragonGloves());
                DropItem(new DragonLegs());
                DropItem(new DrakboneHelm());
                DropItem(new DreadHelm());
                DropItem(new FemaleLeatherChest());
                DropItem(new FemalePlateChest());
                DropItem(new FemaleStuddedChest());
                DropItem(new HeavyPlateJingasa());
                DropItem(new Helmet());
                DropItem(new HideChest());
                DropItem(new LeatherArms());
                DropItem(new LeatherBoots());
                DropItem(new LeatherBustierArms());
                DropItem(new LeatherCap());
                DropItem(new LeatherChest());
                DropItem(new LeatherCloak());
                DropItem(new LeatherDo());
                DropItem(new LeatherGloves());
                DropItem(new LeatherGorget());
                DropItem(new LeatherHaidate());
                DropItem(new LeatherHiroSode());
                DropItem(new LeatherJingasa());
                DropItem(new LeatherLegs());
                DropItem(new LeatherMempo());
                DropItem(new LeatherNinjaHood());
                DropItem(new LeatherNinjaJacket());
                DropItem(new LeatherNinjaMitts());
                DropItem(new LeatherNinjaPants());
                DropItem(new LeatherRobe());
                DropItem(new LeatherSandals());
                DropItem(new LeatherShoes());
                DropItem(new LeatherShorts());
                DropItem(new LeatherSkirt());
                DropItem(new LeatherSoftBoots());
                DropItem(new LeatherSuneate());
                DropItem(new LeatherThighBoots());
                DropItem(new LightPlateJingasa());
                DropItem(new NorseHelm());
                DropItem(new OniwabanBoots());
                DropItem(new OniwabanGloves());
                DropItem(new OniwabanHood());
                DropItem(new OniwabanLeggings());
                DropItem(new OniwabanTunic());
                DropItem(new OrcHelm());
                DropItem(new PlateArms());
                DropItem(new PlateBattleKabuto());
                DropItem(new PlateChest());
                DropItem(new PlateDo());
                DropItem(new PlateGloves());
                DropItem(new PlateGorget());
                DropItem(new PlateHaidate());
                DropItem(new PlateHatsuburi());
                DropItem(new PlateHelm());
                DropItem(new PlateHiroSode());
                DropItem(new PlateLegs());
                DropItem(new PlateMempo());
                DropItem(new PlateSkirt());
                DropItem(new PlateSuneate());
                DropItem(new RingmailArms());
                DropItem(new RingmailChest());
                DropItem(new RingmailGloves());
                DropItem(new RingmailLegs());
                DropItem(new RingmailSkirt());
                DropItem(new RoyalArms());
                DropItem(new RoyalBoots());
                DropItem(new RoyalChest());
                DropItem(new RoyalGloves());
                DropItem(new RoyalGorget());
                DropItem(new RoyalHelm());
                DropItem(new RoyalsLegs());
                DropItem(new SavageArms());
                DropItem(new SavageChest());
                DropItem(new SavageGloves());
                DropItem(new SavageHelm());
                DropItem(new SavageLegs());
                DropItem(new ScaledArms());
                DropItem(new ScaledChest());
                DropItem(new ScaledGloves());
                DropItem(new ScaledGorget());
                DropItem(new ScaledHelm());
                DropItem(new ScaledLegs());
                DropItem(new ScalyArms());
                DropItem(new ScalyBoots());
                DropItem(new ScalyChest());
                DropItem(new ScalyGloves());
                DropItem(new ScalyGorget());
                DropItem(new ScalyHelm());
                DropItem(new ScalyLegs());
                DropItem(new ShinobiCowl());
                DropItem(new ShinobiHood());
                DropItem(new ShinobiMask());
                DropItem(new ShinobiRobe());
                DropItem(new SmallPlateJingasa());
                DropItem(new StagCap());
                DropItem(new StandardPlateKabuto());
                DropItem(new StuddedArms());
                DropItem(new StuddedBustierArms());
                DropItem(new StuddedChest());
                DropItem(new StuddedDo());
                DropItem(new StuddedGloves());
                DropItem(new StuddedGorget());
                DropItem(new StuddedHaidate());
                DropItem(new StuddedHideChest());
                DropItem(new StuddedHiroSode());
                DropItem(new StuddedLegs());
                DropItem(new StuddedMempo());
                DropItem(new StuddedSkirt());
                DropItem(new StuddedSuneate());
                DropItem(new WolfCap());
                DropItem(new WoodenPlateArms());
                DropItem(new WoodenPlateChest());
                DropItem(new WoodenPlateGloves());
                DropItem(new WoodenPlateGorget());
                DropItem(new WoodenPlateHelm());
                DropItem(new WoodenPlateLegs());

                DropItem(new RangerArms());
                DropItem(new RangerChest());
                DropItem(new RangerGloves());
                DropItem(new RangerGorget());
                DropItem(new RangerLegs());

                DropItem(new FemaleLeafChest());

               


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Armors(Serial serial) : base(serial)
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