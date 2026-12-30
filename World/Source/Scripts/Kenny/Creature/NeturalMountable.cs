namespace Server.Mobiles
{
    public abstract class NeturalMountable : BaseMount
    {

        public NeturalMountable( 
            string name,
            int bodyID,
            int itemID,
            AIType aiType, 
            FightMode fightMode,
            int rangePerception,
            int rangeFight, 
            double activeSpeed, 
            double passiveSpeed) : base(name, bodyID, itemID, aiType, fightMode, rangePerception, rangeFight, activeSpeed, passiveSpeed)
        {
       
        }

        public NeturalMountable(Serial serial) : base(serial)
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