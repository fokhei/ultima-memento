using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_NecromancyScrolls : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_NecromancyScrolls()
        {
            m_Opened = false;
            Name = "Necromancy Scrolls";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new AnimateDeadScroll());
                DropItem(new BloodOathScroll());
                DropItem(new CorpseSkinScroll());
                DropItem(new CurseWeaponScroll());
                DropItem(new EvilOmenScroll());
                DropItem(new ExorcismScroll());
                DropItem(new HorrificBeastScroll());
                DropItem(new LichFormScroll());
                DropItem(new MindRotScroll());
                DropItem(new PainSpikeScroll());
                DropItem(new PoisonStrikeScroll());
                DropItem(new StrangleScroll());
                DropItem(new SummonFamiliarScroll());
                DropItem(new VampiricEmbraceScroll());
                DropItem(new VengefulSpiritScroll());
                DropItem(new WitherScroll());
                DropItem(new WraithFormScroll());
                            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_NecromancyScrolls(Serial serial) : base(serial)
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