namespace Server.Items
{
	public abstract class BaseSkull : Item
	{
		
		public BaseSkull(int itemID): base(itemID)
		{
		}
		
		public BaseSkull( Serial serial ) : base( serial )
		{
		}
		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 1 ); // version
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}