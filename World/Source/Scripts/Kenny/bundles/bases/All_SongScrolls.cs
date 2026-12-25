using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_SongScrolls : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_SongScrolls()
        {
            m_Opened = false;
            Name = "SongScrolls";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new FireThrenodyScroll());
                DropItem(new IceThrenodyScroll());
                DropItem(new IceCarolScroll());
                DropItem(new MagicFinaleScroll());
                DropItem(new SheepfoeMamboScroll());
                DropItem(new FireCarolScroll());
                DropItem(new MagesBalladScroll());
                DropItem(new PoisonThrenodyScroll());
                DropItem(new EnchantingEtudeScroll());
                DropItem(new EnergyThrenodyScroll());
                DropItem(new FoeRequiemScroll());
                DropItem(new KnightsMinneScroll());
                DropItem(new PoisonCarolScroll());
                DropItem(new SinewyEtudeScroll());
                DropItem(new EnergyCarolScroll());
                DropItem(new ArmysPaeonScroll());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_SongScrolls(Serial serial) : base(serial)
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