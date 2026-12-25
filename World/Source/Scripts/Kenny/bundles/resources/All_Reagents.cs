using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Reagents : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Reagents()
        {
            m_Opened = false;
            Name = "Reagents";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new BatWing(amount));
                DropItem(new BeetleShell(amount));
                DropItem(new BitterRoot(amount));
                DropItem(new BlackPearl(amount));
                DropItem(new BlackSand(amount));
                DropItem(new Bloodmoss(amount));
                DropItem(new BloodRose(amount));
                DropItem(new Brimstone(amount));
                DropItem(new ButterflyWings(amount));
                DropItem(new DaemonBlood(amount));
                DropItem(new DriedToad(amount));
                DropItem(new EyeOfToad(amount));
                DropItem(new FairyEgg(amount));
                DropItem(new GargoyleEar(amount));
                DropItem(new Garlic(amount));
                DropItem(new Ginseng(amount));
                DropItem(new GraveDust(amount));
                DropItem(new Maggot(amount));
                DropItem(new MandrakeRoot(amount));
                DropItem(new MoonCrystal(amount));
                DropItem(new MummyWrap(amount));
                DropItem(new Nightshade(amount));
                DropItem(new NoxCrystal(amount));
                DropItem(new PigIron(amount));
                DropItem(new PixieSkull(amount));
                DropItem(new RedLotus(amount));
                DropItem(new SeaSalt(amount));
                DropItem(new SilverWidow(amount));
                DropItem(new SpidersSilk(amount));
                DropItem(new SulfurousAsh(amount));
                DropItem(new SwampBerries(amount));
                DropItem(new VioletFungus(amount));
                DropItem(new WerewolfClaw(amount));
                DropItem(new Wolfsbane(amount));


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Reagents(Serial serial) : base(serial)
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