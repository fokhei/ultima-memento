using System;
using Server;
using Server.Engines.Mahjong;
using Server.Items;

namespace Server.Items
{
    public class All_Junks : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Junks()
        {
            m_Opened = false;
            Name = "Junks";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
               
                DropItem(new Beeswax());
                DropItem(new CeramicMug());
                
                DropItem(new Fork());
                DropItem(new ForkLeft());
                DropItem(new ForkRight());
                DropItem(new GlassMug());
                DropItem(new Goblet());
                DropItem(new Knife());
                DropItem(new KnifeLeft());
                DropItem(new KnifeRight());
                DropItem(new OilCloth());
                DropItem(new PewterMug());
                DropItem(new Pillows());
                DropItem(new Plate());
                DropItem(new Pouch());
                DropItem(new RustyJunk());
                DropItem(new Scales());
                DropItem(new SkullMug());
                DropItem(new Spoon());
                DropItem(new SpoonLeft());
                DropItem(new SpoonRight());
                DropItem(new WallTorch());
                DropItem(new WritingBook());
                DropItem(new Bone());

                // -----------------------------
                // Materials
                DropItem(new Cotton{ Amount = amount });
                DropItem(new Flax{ Amount = amount });
                DropItem(new SpoolOfThread{ Amount = amount });
                DropItem(new Wool{ Amount = amount });

                // ------------------------------
                // Components
                DropItem(new Axle());
                DropItem(new AxleGears());
                DropItem(new BarrelHoops());
                DropItem(new BarrelLid());
                DropItem(new BarrelStaves());
                DropItem(new BarrelTap());
                DropItem(new Clock());
                DropItem(new ClockFrame());
                DropItem(new ClockLeft());
                DropItem(new ClockParts());
                DropItem(new ClockRight());
                DropItem(new Gears());
                DropItem(new Hinge());
                DropItem(new SextantParts());
                DropItem(new Springs());
                        

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Junks(Serial serial) : base(serial)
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