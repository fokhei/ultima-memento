using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Server;
using Server.Commands;
using Server.Network;
using Server.Targeting;

namespace Server.Gumps
{
	public class AddGump : Gump
	{
		private const int EntriesPerPage = 12;
		private const int RowStartY = 40;
		private const int RowHeight = 32;
		private const int keywordMinLength = 1;

		private const int PreviewEvenX = 315;
		private const int PreviewOddX = 370;

		// 自行開關搜尋範圍
		private static bool enableItem = true;
		private static bool enableMobile = true;

		private string m_SearchString;
		private Type[] m_SearchResults;
		private int m_Page;
		private bool m_EnableItem;
		private bool m_EnableMobile;

		public static void Initialize()
		{
			CommandSystem.Register( "AddMenu", AccessLevel.GameMaster, new CommandEventHandler( AddMenu_OnCommand ) );
		}

		[Usage( "AddMenu [searchString]" )]
		[Description( "Opens an add menu, with an optional initial search string. This menu allows you to search for Items or Mobiles and add them interactively." )]
		private static void AddMenu_OnCommand( CommandEventArgs e )
		{
			string val = e.ArgString.Trim();
			Type[] types;
			bool explicitSearch = false;

			if ( val.Length == 0 )
			{
				types = Type.EmptyTypes;
			}
			else if ( val.Length < keywordMinLength )
			{
				e.Mobile.SendMessage( "Invalid search string." );
				types = Type.EmptyTypes;
			}
			else
			{
				types = Match( val, enableItem, enableMobile ).ToArray();
				explicitSearch = true;
			}

			e.Mobile.SendGump( new AddGump( e.Mobile, val, 0, types, explicitSearch, enableItem, enableMobile ) );
		}

		public AddGump( Mobile from, string searchString, int page, Type[] searchResults, bool explicitSearch )
			: this( from, searchString, page, searchResults, explicitSearch, enableItem, enableMobile )
		{
		}

		public AddGump( Mobile from, string searchString, int page, Type[] searchResults, bool explicitSearch, bool useItem, bool useMobile ) : base( 50, 50 )
		{
			m_SearchString = searchString;
			m_SearchResults = searchResults;
			m_EnableItem = useItem;
			m_EnableMobile = useMobile;

			int totalResults = searchResults != null ? searchResults.Length : 0;
			int totalPages = Math.Max( 1, (totalResults + EntriesPerPage - 1) / EntriesPerPage );

			if ( page < 0 )
				page = 0;
			else if ( page >= totalPages )
				page = totalPages - 1;

			m_Page = page;

			from.CloseGump( typeof( AddGump ) );

			AddPage( 0 );

			int backWidth = 430;
			int backHeight = RowStartY + (EntriesPerPage * RowHeight) + 46;

			AddBackground( 0, 0, backWidth, backHeight, 5054 );
			AddImageTiled( 10, 10, backWidth - 20, backHeight - 20, 2624 );
			AddAlphaRegion( 10, 10, backWidth - 20, backHeight - 20 );

			AddButton( 14, 12, 4011, 4013, 1, GumpButtonType.Reply, 0 );
			AddTextEntry( 48, 13, 175, 20, 0x480, 0, searchString );

			AddHtmlLocalized( 230, 13, 95, 20, 3010005, 0x7FFF, false, false );
			AddLabel( 330, 13, 0x480, String.Format( "Results: {0}", totalResults ) );

			if ( totalResults > 0 )
			{
				int start = m_Page * EntriesPerPage;
				int end = Math.Min( start + EntriesPerPage, totalResults );

				for ( int i = start; i < end; ++i )
				{
					int row = i - start;
					int y = RowStartY + (row * RowHeight);
					Type t = searchResults[i];

					if ( row > 0 )
					{
						int dividerY = y - 1;
						AddImageTiled( 14, dividerY, backWidth - 28, 1, 2624 );
						AddAlphaRegion( 14, dividerY, backWidth - 28, 1 );
					}

					AddButton( 14, y + 4, 4023, 4025, 4 + i, GumpButtonType.Reply, 0 );
					AddLabelCropped( 48, y + 5, 205, 20, 0x480, t.Name );

					int itemID, hue;

					if ( TryGetPreviewGraphic( t, out itemID, out hue ) )
					{
						// 梅花間竹：奇偶列交錯 X 中心，降低相鄰兩列預覽圖重疊機率
						int previewCenterX = (row % 2 == 0) ? PreviewEvenX : PreviewOddX;
						int previewCenterY = y + (RowHeight / 2);

						if ( itemID < ItemBounds.Table.Length )
						{
							Rectangle2D bounds = ItemBounds.Table[itemID];

							if ( bounds.Height < (RowHeight * 2) )
							{
								int drawX = previewCenterX - (bounds.Width / 2) - bounds.X;
								int drawY = bounds.Height < RowHeight
									? previewCenterY - (bounds.Height / 2) - bounds.Y
									: y + RowHeight - 2 - bounds.Height - bounds.Y;

								if ( hue > 0 )
									AddItem( drawX, drawY, itemID, hue );
								else
									AddItem( drawX, drawY, itemID );
							}
						}
						else
						{
							if ( hue > 0 )
								AddItem( previewCenterX - 15, y + 2, itemID, hue );
							else
								AddItem( previewCenterX - 15, y + 2, itemID );
						}
					}
				}
			}
			else
			{
				AddLabel( 18, 46, 0x480, explicitSearch ? "Nothing matched your search terms." : "No results to display!!" );
			}

			int footerY = backHeight - 32;
			bool hasPrev = m_Page > 0;
			bool hasNext = ((m_Page + 1) * EntriesPerPage) < totalResults;

			if ( hasPrev )
				AddButton( 14, footerY, 4014, 4016, 2, GumpButtonType.Reply, 0 );
			else
				AddImage( 14, footerY, 4014 );

			AddHtmlLocalized( 48, footerY + 1, 110, 20, 1061028, hasPrev ? 0x7FFF : 0x5EF7, false, false ); // Previous page

			AddLabel( 168, footerY + 1, 0x480, String.Format( "Page {0}/{1}", m_Page + 1, totalPages ) );

			if ( hasNext )
				AddButton( 275, footerY, 4005, 4007, 3, GumpButtonType.Reply, 0 );
			else
				AddImage( 275, footerY, 4005 );

			AddHtmlLocalized( 309, footerY + 1, 110, 20, 1061027, hasNext ? 0x7FFF : 0x5EF7, false, false ); // Next page
		}

		private static bool TryGetPreviewGraphic( Type t, out int itemID, out int hue )
		{
			itemID = -1;
			hue = 0;

			if ( t == null || t.IsAbstract )
				return false;

			ConstructorInfo ctor = t.GetConstructor( Type.EmptyTypes );
			if ( ctor == null || !ctor.IsDefined( typeof( ConstructableAttribute ), false ) )
				return false;

			if ( typeofItem.IsAssignableFrom( t ) )
			{
				Item temp = null;

				try
				{
					temp = (Item)ctor.Invoke( null );
					if ( temp != null )
					{
						itemID = temp.ItemID;
						hue = temp.Hue;
						return itemID > 1;
					}
				}
				catch
				{
					return false;
				}
				finally
				{
					if ( temp != null && !temp.Deleted )
						temp.Delete();
				}
			}
			else if ( typeofMobile.IsAssignableFrom( t ) )
			{
				Mobile temp = null;

				try
				{
					temp = (Mobile)ctor.Invoke( null );
					if ( temp != null )
					{
						hue = temp.Hue;

						if ( temp.Body.IsHuman )
						{
							itemID = 0x20CD; // 人形角色預設小雕像
						}
						else
						{
							// itemID = ShrinkTable.Lookup( temp );
							// if ( itemID <= 1 )
							// 	itemID = 0x20CD; // 查無對應縮小圖示時的備用圖示
							
						}

						return itemID > 1;
					}
				}
				catch
				{
					return false;
				}
				finally
				{
					if ( temp != null && !temp.Deleted )
						temp.Delete();
				}
			}

			return false;
		}

		private static Type typeofItem = typeof( Item ), typeofMobile = typeof( Mobile );

		private static void Match( string match, Type[] types, List<Type> results, bool useItem, bool useMobile )
		{
			if ( match.Length == 0 || ( !useItem && !useMobile ) )
				return;

			match = match.ToLower();

			for ( int i = 0; i < types.Length; ++i )
			{
				Type t = types[i];

				bool isAllowedType = ( useMobile && typeofMobile.IsAssignableFrom( t ) ) || ( useItem && typeofItem.IsAssignableFrom( t ) );

				if ( isAllowedType && t.Name.ToLower().IndexOf( match ) >= 0 && !results.Contains( t ) )
				{
					ConstructorInfo[] ctors = t.GetConstructors();

					for ( int j = 0; j < ctors.Length; ++j )
					{
						if ( ctors[j].GetParameters().Length == 0 && ctors[j].IsDefined( typeof( ConstructableAttribute ), false ) )
						{
							results.Add( t );
							break;
						}
					}
				}
			}
		}

		public static List<Type> Match( string match )
		{
			return Match( match, enableItem, enableMobile );
		}

		public static List<Type> Match( string match, bool useItem, bool useMobile )
		{
			List<Type> results = new List<Type>();
			Type[] types;

			Assembly[] asms = ScriptCompiler.Assemblies;

			for ( int i = 0; i < asms.Length; ++i )
			{
				types = ScriptCompiler.GetTypeCache( asms[i] ).Types;
				Match( match, types, results, useItem, useMobile );
			}

			types = ScriptCompiler.GetTypeCache( Core.Assembly ).Types;
			Match( match, types, results, useItem, useMobile );

			results.Sort( new TypeNameComparer() );

			return results;
		}

		private class TypeNameComparer : IComparer<Type>
		{
			public int Compare( Type x, Type y )
			{
				return x.Name.CompareTo( y.Name );
			}
		}

		public class InternalTarget : Target
		{
			private Type m_Type;
			private Type[] m_SearchResults;
			private string m_SearchString;
			private int m_Page;
			private bool m_EnableItem;
			private bool m_EnableMobile;

			public InternalTarget( Type type, Type[] searchResults, string searchString, int page, bool useItem, bool useMobile ) : base( -1, true, TargetFlags.None )
			{
				m_Type = type;
				m_SearchResults = searchResults;
				m_SearchString = searchString;
				m_Page = page;
				m_EnableItem = useItem;
				m_EnableMobile = useMobile;
			}

			protected override void OnTarget( Mobile from, object o )
			{
				IPoint3D p = o as IPoint3D;

				if ( p != null )
				{
					if ( p is Item )
						p = ((Item)p).GetWorldTop();
					else if ( p is Mobile )
						p = ((Mobile)p).Location;

					Server.Commands.Add.Invoke( from, new Point3D( p ), new Point3D( p ), new string[]{ m_Type.Name } );

					from.Target = new InternalTarget( m_Type, m_SearchResults, m_SearchString, m_Page, m_EnableItem, m_EnableMobile );
				}
			}

			protected override void OnTargetCancel( Mobile from, TargetCancelType cancelType )
			{
				if ( cancelType == TargetCancelType.Canceled )
					from.SendGump( new AddGump( from, m_SearchString, m_Page, m_SearchResults, true, m_EnableItem, m_EnableMobile ) );
			}
		}

		public override void OnResponse( NetState sender, RelayInfo info )
		{
			Mobile from = sender.Mobile;

			switch ( info.ButtonID )
			{
				case 1: // Search
				{
					TextRelay te = info.GetTextEntry( 0 );
					string match = ( te == null ? "" : te.Text.Trim() );

					if ( match.Length < keywordMinLength )
					{
						from.SendMessage( "Invalid search string." );
						from.SendGump( new AddGump( from, match, m_Page, m_SearchResults, false, m_EnableItem, m_EnableMobile ) );
					}
					else
					{
						from.SendGump( new AddGump( from, match, 0, Match( match, enableItem, enableMobile ).ToArray(), true, enableItem, enableMobile ) );
					}

					break;
				}
				case 2: // Previous page
				{
					if ( m_Page > 0 )
						from.SendGump( new AddGump( from, m_SearchString, m_Page - 1, m_SearchResults, true, m_EnableItem, m_EnableMobile ) );

					break;
				}
				case 3: // Next page
				{
					if ( ((m_Page + 1) * EntriesPerPage) < m_SearchResults.Length )
						from.SendGump( new AddGump( from, m_SearchString, m_Page + 1, m_SearchResults, true, m_EnableItem, m_EnableMobile ) );

					break;
				}
				default:
				{
					int index = info.ButtonID - 4;

					if ( index >= 0 && index < m_SearchResults.Length )
					{
						from.SendMessage( "Where do you wish to place this object? <ESC> to cancel." );
						from.Target = new InternalTarget( m_SearchResults[index], m_SearchResults, m_SearchString, m_Page, m_EnableItem, m_EnableMobile );
					}

					break;
				}
			}
		}
	}
}
