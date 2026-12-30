using System;
using Server;
using Server.Items;

namespace Server.Items
{
	public class GachaponHenchmanArcherItem : HenchmanArcherItem
	{
		[Constructable]
		public GachaponHenchmanArcherItem()
        {
		}
		
		public GachaponHenchmanArcherItem( Serial serial ) : base( serial )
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

    public class GachaponHenchmanFighterItem : HenchmanFighterItem
	{
		[Constructable]
		public GachaponHenchmanFighterItem()
        {
		}
		
		public GachaponHenchmanFighterItem( Serial serial ) : base( serial )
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

    public class GachaponHenchmanMonsterItem : HenchmanMonsterItem
	{
		[Constructable]
		public GachaponHenchmanMonsterItem()
        {
		}
		
		public GachaponHenchmanMonsterItem( Serial serial ) : base( serial )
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


    public class GachaponHenchmannWizardItem : HenchmanWizardItem
	{
		[Constructable]
		public GachaponHenchmannWizardItem()
        {
		}
		
		public GachaponHenchmannWizardItem( Serial serial ) : base( serial )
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