
namespace Server.Items
{
	public abstract class ResourceBundle : BaseBundle
	{
		
		public ResourceBundle()
		{
		}
		public ResourceBundle( Serial serial ) : base( serial )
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