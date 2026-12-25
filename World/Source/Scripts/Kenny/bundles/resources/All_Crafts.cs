using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_Crafts : ResourceBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Crafts()
        {
            m_Opened = false;
            Name = "Crafts";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                int amount = 50;
                DropItem(new AmethystBlocks(amount));
                DropItem(new ArcaneScroll(amount));
                DropItem(new BlankScroll(amount));
                DropItem(new Board(amount));
                DropItem(new Bottle(amount));
                DropItem(new BrittleSkeletal(amount));
                DropItem(new DemonSkins(amount));
                DropItem(new Fabric(amount));
                DropItem(new Feather(amount));
                DropItem(new Granite(amount));
                DropItem(new Hides(amount));
                DropItem(new IronIngot(amount));
                DropItem(new IronOre(amount));
                DropItem(new Jar(amount));
                DropItem(new Leather(amount));
                DropItem(new Log(amount));
                DropItem(new RedScales(amount));
                DropItem(new Sand { Amount = amount });
                DropItem(new Shaft(amount));
                DropItem(new SpoolOfThread(amount));
                DropItem(new Wool{ Amount = amount });
                DropItem(new Cotton{ Amount = amount });
                DropItem(new Flax{ Amount = amount });



                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Crafts(Serial serial) : base(serial)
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