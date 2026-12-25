
namespace Server.Items
{
	public abstract class EquipmentBundle : BaseBundle
	{
		public EquipmentBundle()
		{
		}
		public EquipmentBundle( Serial serial ) : base( serial )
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