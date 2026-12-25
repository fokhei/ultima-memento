
namespace Server.Items
{
	public abstract class BaseBundle : Bag
	{
		
		public BaseBundle()
		{
		}
		
		public BaseBundle( Serial serial ) : base( serial )
		{
		}
		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
		}
	}
}