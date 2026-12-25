using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_HighPotions : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_HighPotions()
        {
            m_Opened = false;
            Name = "HighPotions";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new AutoResPotion());
                DropItem(new BottleOfAcid { Amount = amount });
                DropItem(new DeadlyPoisonPotion { Amount = amount });
                DropItem(new DurabilityPotion { Amount = amount });
                DropItem(new GenderPotion());
                DropItem(new GoldenSerpentVenom { Amount = amount });
                DropItem(new GreaterAgilityPotion { Amount = amount });
                DropItem(new GreaterConflagrationPotion { Amount = amount });
                DropItem(new GreaterConfusionBlastPotion { Amount = amount });
                DropItem(new GreaterCurePotion { Amount = amount });
                DropItem(new GreaterExplosionPotion { Amount = amount });
                DropItem(new GreaterFrostbitePotion { Amount = amount });
                DropItem(new GreaterHealPotion { Amount = amount });
                DropItem(new GreaterInvisibilityPotion { Amount = amount });
                DropItem(new GreaterManaPotion { Amount = amount });
                DropItem(new GreaterRejuvenatePotion { Amount = amount });
                DropItem(new GreaterStrengthPotion { Amount = amount });
                DropItem(new InvulnerabilityPotion { Amount = amount });
                DropItem(new LethalPoisonPotion { Amount = amount });
                DropItem(new NightSightPotion { Amount = amount });
                DropItem(new PotionOfDexterity { Amount = amount });
                DropItem(new PotionOfMight { Amount = amount });
                DropItem(new PotionOfWisdom { Amount = amount });
                DropItem(new RepairPotion { Amount = amount });
                DropItem(new ResurrectPotion { Amount = amount });
                DropItem(new SuperPotion { Amount = amount });
                DropItem(new TotalRefreshPotion { Amount = amount });
                DropItem(new TransmutationPotion { Amount = amount });


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_HighPotions(Serial serial) : base(serial)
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