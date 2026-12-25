using System;
using Server;
using Server.Items;

namespace Server.Items
{
	public class GachaponDynamicBook : DynamicBook
	{
		[Constructable]
		public GachaponDynamicBook()
        {
		}
		
		public GachaponDynamicBook( Serial serial ) : base( serial )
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