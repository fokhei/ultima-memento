namespace Server.Mobiles
{
    public abstract class ElementalismSummoned : BaseCreature
    {

        public ElementalismSummoned( 
            AIType aiType, 
            FightMode fightMode,
            int rangePerception,
            int rangeFight, 
            double activeSpeed, 
            double passiveSpeed) : base(aiType, fightMode, rangePerception, rangeFight, activeSpeed, passiveSpeed)
        {
       
        }

        public ElementalismSummoned(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)1); // version
        }
        
        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }

    }
}