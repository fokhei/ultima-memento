namespace Server.Items
{
    public abstract class BaseHouseSign : Item
    {

        public BaseHouseSign(int itemID) : base(itemID)
        {
        }

        public BaseHouseSign(Serial serial) : base(serial)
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