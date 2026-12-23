using System;
using Server;
using Server.Items;

namespace Server.Items
{
    public class All_ScienceFictions : Bag
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_ScienceFictions()
        {
            m_Opened = false;
            Name = "Science Fictions";
        }

        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                DropItem(new ArtifactManual());
                DropItem(new Bandage());
                DropItem(new Bedroll());
                DropItem(new Bottle());
                DropItem(new CampersTent());
                DropItem(new Chainsaw());
                DropItem(new DataPad());
                DropItem(new DuctTape());
                DropItem(new FirstAidKit());
                DropItem(new Fork());
                DropItem(new ForkLeft());
                DropItem(new ForkRight());
                DropItem(new GlassMug());
                DropItem(new Jar());
                DropItem(new Knife());
                DropItem(new KnifeLeft());
                DropItem(new KnifeRight());
                DropItem(new Krystal());
                DropItem(new LandmineSetup());
                DropItem(new Lockpick());
                DropItem(new MasterSkeletonsKey());
                DropItem(new MaterialLiquifier());
                DropItem(new Pillows());
                DropItem(new PlasmaGrenade());				
                DropItem(new DataPad());
                DropItem(new PlasmaTorch());
                DropItem(new Plate());
                DropItem(new PortableSmelter());
                DropItem(new PuzzleCube());
                DropItem(new RobotBatteries());
                DropItem(new RobotBolt());
                DropItem(new RobotCircuitBoard());
                DropItem(new RobotEngineParts());
                DropItem(new RobotGears());
                DropItem(new RobotOil());
                DropItem(new RobotSheetMetal());
                DropItem(new RobotTransistor());
                DropItem(new SciFiJunk());
                DropItem(new SkeletonsKey());
                DropItem(new SmallTent());
                DropItem(new Spoon());
                DropItem(new SpoonLeft());
                DropItem(new SpoonRight());
                DropItem(new Spyglass());
                DropItem(new ThermalDetonator());
            

                m_Opened = true;
            }

            base.Open(from);
        }

        public All_ScienceFictions(Serial serial) : base(serial)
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