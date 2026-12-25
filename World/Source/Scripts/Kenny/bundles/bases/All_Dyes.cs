using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Dyes : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Dyes()
        {
            m_Opened = false;
            Name = "Dyes";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {


                DropItem(new AllDyeTubsArmor());
                DropItem(new AllDyeTubsBookRune());
                DropItem(new AllDyeTubsBookSpell());
                DropItem(new AllDyeTubsFurniture());
                DropItem(new AllDyeTubsMountEthereal());
                DropItem(new AllDyeTubsWeapon());
                DropItem(new AssassinDyeTub());
                DropItem(new BlackDyeTub());
                DropItem(new BlazeDyeTub());
                DropItem(new ColoringBook());
                DropItem(new Dyes());
                DropItem(new DyeTub());
                DropItem(new FurnitureDyeTub());
                DropItem(new LeatherDyeTub());
                DropItem(new MagicPigment());
                DropItem(new RewardBlackDyeTub());
                DropItem(new RunebookDyeTub());
                DropItem(new SpecialDyeTub());
                DropItem(new StatuetteDyeTub());
                DropItem(new WhiteDyeTub());
                DropItem(new HueVacuumTube());
                DropItem(new WandOfColors());

                // random dyes source 
                for (var i = 0; i < 3; i++)
				{
                    DropItem(new MagicalDyes());
                    DropItem(new UnusualDyes());
                }
        
                    
                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Dyes(Serial serial) : base(serial)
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