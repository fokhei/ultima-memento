using System;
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
        private const int RowStartY = 66;
        private const int RowHeight = 32;
        private const int KeywordMinLength = 0;

        private const int PreviewEvenX = 325;
        private const int PreviewOddX = 385;

        // Button IDs
        private const int ButtonCloseOrEnter = 0;
        private const int ButtonSearch = 1;
        private const int ButtonPrevPage = 2;
        private const int ButtonNextPage = 3;
        private const int ButtonGoPage = 4;
        private const int ButtonResultBase = 100;

        // Check / Switch IDs
        private const int CheckItem = 1;
        private const int CheckMobile = 2;

        // TextEntry IDs
        private const int EntryKeyword = 0;
        private const int EntryPage = 1;

        private static readonly Type TypeOfItem = typeof(Item);
        private static readonly Type TypeOfMobile = typeof(Mobile);

        private readonly string m_SearchString;
        private readonly Type[] m_SearchResults;
        private readonly int m_Page;
        private readonly bool m_ExplicitSearch;
        private readonly bool m_EnableItem;
        private readonly bool m_EnableMobile;

        public static void Initialize()
        {
            CommandSystem.Register("AddMenu", AccessLevel.GameMaster, new CommandEventHandler(AddMenu_OnCommand));
        }

        [Usage("AddMenu [searchString]")]
        [Description("Opens an add menu to search and place Items or Mobiles.")]
        private static void AddMenu_OnCommand(CommandEventArgs e)
        {
            string keyword = e.ArgString.Trim();
            bool useItem = true;
            bool useMobile = true;

            Type[] results = SearchTypes(keyword, useItem, useMobile);
            e.Mobile.SendGump(new AddGump(e.Mobile, keyword, 0, results, true, useItem, useMobile));
        }

        public AddGump(Mobile from, string searchString, int page, Type[] searchResults, bool explicitSearch)
            : this(from, searchString, page, searchResults, explicitSearch, true, true)
        {
        }

        public AddGump(
            Mobile from,
            string searchString,
            int page,
            Type[] searchResults,
            bool explicitSearch,
            bool enableItem,
            bool enableMobile)
            : base(50, 50)
        {
            m_SearchString = searchString ?? String.Empty;
            m_SearchResults = searchResults ?? Type.EmptyTypes;
            m_ExplicitSearch = explicitSearch;
            m_EnableItem = enableItem;
            m_EnableMobile = enableMobile;

            int totalPages = GetTotalPages();
            m_Page = Math.Max(0, Math.Min(page, totalPages - 1));

            from.CloseGump(typeof(AddGump));

            BuildLayout(totalPages);
        }

        private int GetTotalPages()
        {
            return Math.Max(1, (m_SearchResults.Length + EntriesPerPage - 1) / EntriesPerPage);
        }

        #region UI Layout

        private void BuildLayout(int totalPages)
        {
            int width = 460;
            int height = RowStartY + (EntriesPerPage * RowHeight) + 46;

            AddPage(0);
            AddBackground(0, 0, width, height, 5054);
            AddImageTiled(10, 10, width - 20, height - 20, 2624);
            AddAlphaRegion(10, 10, width - 20, height - 20);

            BuildSearchBar();
            BuildFilterBar();
            BuildResults(width);
            BuildFooter(height, totalPages);
        }

        private void BuildSearchBar()
        {
            AddButton(14, 12, 4011, 4013, ButtonSearch, GumpButtonType.Reply, 0);
            AddTextEntry(48, 13, 190, 20, 0x480, EntryKeyword, m_SearchString);

            AddHtmlLocalized(246, 13, 95, 20, 3010005, 0x7FFF, false, false);
            AddLabel(346, 13, 0x480, String.Format("Results: {0}", m_SearchResults.Length));
        }

        private void BuildFilterBar()
        {
            int y = 38;

            AddCheck(14, y, 210, 211, m_EnableItem, CheckItem);
            AddLabel(40, y + 1, 0x480, "Items");

            AddCheck(105, y, 210, 211, m_EnableMobile, CheckMobile);
            AddLabel(131, y + 1, 0x480, "Mobiles");

            AddLabel(215, y + 1, 0x5EF7, "Enter to search (blank = all)");
        }

        private void BuildResults(int width)
        {
            if (m_SearchResults.Length == 0)
            {
                string message = m_ExplicitSearch ? "Nothing matched your search terms." : "No results to display!!";
                AddLabel(18, RowStartY + 6, 0x480, message);
                return;
            }

            int start = m_Page * EntriesPerPage;
            int end = Math.Min(start + EntriesPerPage, m_SearchResults.Length);

            for (int i = start; i < end; i++)
            {
                int row = i - start;
                int y = RowStartY + (row * RowHeight);
                Type type = m_SearchResults[i];

                if (row > 0)
                {
                    AddImageTiled(14, y - 1, width - 28, 1, 2624);
                    AddAlphaRegion(14, y - 1, width - 28, 1);
                }

                AddButton(14, y + 4, 4023, 4025, ButtonResultBase + i, GumpButtonType.Reply, 0);
                AddLabelCropped(48, y + 5, 225, 20, 0x480, type.Name);

                DrawPreviewGraphic(type, row, y);
            }
        }

        private void DrawPreviewGraphic(Type type, int row, int y)
        {
            int itemID;
            int hue;

            if (!TryGetPreviewGraphic(type, out itemID, out hue))
                return;

            int centerX = (row % 2 == 0) ? PreviewEvenX : PreviewOddX;
            int centerY = y + (RowHeight / 2);

            if (itemID < ItemBounds.Table.Length)
            {
                Rectangle2D bounds = ItemBounds.Table[itemID];
                if (bounds.Height >= RowHeight * 2)
                    return;

                int drawX = centerX - (bounds.Width / 2) - bounds.X;
                int drawY = bounds.Height < RowHeight
                    ? centerY - (bounds.Height / 2) - bounds.Y
                    : y + RowHeight - 2 - bounds.Height - bounds.Y;

                if (hue > 0)
                    AddItem(drawX, drawY, itemID, hue);
                else
                    AddItem(drawX, drawY, itemID);
            }
            else
            {
                if (hue > 0)
                    AddItem(centerX - 15, y + 2, itemID, hue);
                else
                    AddItem(centerX - 15, y + 2, itemID);
            }
        }

        private void BuildFooter(int height, int totalPages)
        {
            int footerY = height - 32;
            bool hasPrev = m_Page > 0;
            bool hasNext = (m_Page + 1) < totalPages;

            // 上一頁
            if (hasPrev)
                AddButton(14, footerY, 4014, 4016, ButtonPrevPage, GumpButtonType.Reply, 0);
            else
                AddImage(14, footerY, 4014);

            AddHtmlLocalized(48, footerY + 1, 78, 20, 1061028, hasPrev ? 0x7FFF : 0x5EF7, false, false);

            // 頁碼顯示
            AddLabel(132, footerY + 1, 0x480, String.Format("{0}/{1}", m_Page + 1, totalPages));

            // 下一頁
            if (hasNext)
                AddButton(194, footerY, 4005, 4007, ButtonNextPage, GumpButtonType.Reply, 0);
            else
                AddImage(194, footerY, 4005);

            AddHtmlLocalized(228, footerY + 1, 78, 20, 1061027, hasNext ? 0x7FFF : 0x5EF7, false, false);

            // 輸入頁碼跳頁
            AddLabel(316, footerY + 1, 0x480, "Page:");
            AddBackground(354, footerY, 48, 22, 9350);
            AddTextEntry(358, footerY + 1, 40, 20, 0x480, EntryPage, (m_Page + 1).ToString());
            AddButton(408, footerY, 4005, 4007, ButtonGoPage, GumpButtonType.Reply, 0);
        }

        #endregion

        #region Search & Preview

        private static bool TryGetPreviewGraphic(Type type, out int itemID, out int hue)
        {
            itemID = -1;
            hue = 0;

            if (type == null || type.IsAbstract)
                return false;

            ConstructorInfo ctor = type.GetConstructor(Type.EmptyTypes);
            if (ctor == null || !ctor.IsDefined(typeof(ConstructableAttribute), false))
                return false;

            if (TypeOfItem.IsAssignableFrom(type))
            {
                Item temp = null;
                try
                {
                    temp = ctor.Invoke(null) as Item;
                    if (temp == null)
                        return false;

                    itemID = temp.ItemID;
                    hue = temp.Hue;
                    return itemID > 1;
                }
                catch
                {
                    return false;
                }
                finally
                {
                    if (temp != null && !temp.Deleted)
                        temp.Delete();
                }
            }

            if (TypeOfMobile.IsAssignableFrom(type))
            {
                Mobile temp = null;
                try
                {
                    temp = ctor.Invoke(null) as Mobile;
                    if (temp == null)
                        return false;

                    hue = temp.Hue;
                    itemID = temp.Body.IsHuman ? 0x20CD : -1;
                    return itemID > 1;
                }
                catch
                {
                    return false;
                }
                finally
                {
                    if (temp != null && !temp.Deleted)
                        temp.Delete();
                }
            }

            return false;
        }

        public static List<Type> Match(string match)
        {
            return new List<Type>(SearchTypes(match, true, true));
        }

        public static Type[] SearchTypes(string match, bool enableItem, bool enableMobile)
        {
            if (!enableItem && !enableMobile)
                return Type.EmptyTypes;

            string needle = (match ?? String.Empty).Trim().ToLower();
            HashSet<Type> seen = new HashSet<Type>();
            List<Type> results = new List<Type>();

            Assembly[] asms = ScriptCompiler.Assemblies;
            for (int i = 0; i < asms.Length; i++)
                CollectMatches(ScriptCompiler.GetTypeCache(asms[i]).Types, needle, enableItem, enableMobile, seen, results);

            CollectMatches(ScriptCompiler.GetTypeCache(Core.Assembly).Types, needle, enableItem, enableMobile, seen, results);

            results.Sort(new TypeNameComparer());
            return results.ToArray();
        }

        private class TypeNameComparer : IComparer<Type>
        {
            public int Compare(Type x, Type y)
            {
                return String.Compare(x.Name, y.Name, StringComparison.Ordinal);
            }
        }

        private static void CollectMatches(
            Type[] types,
            string needle,
            bool enableItem,
            bool enableMobile,
            HashSet<Type> seen,
            List<Type> results)
        {
            for (int i = 0; i < types.Length; i++)
            {
                Type type = types[i];
                if (type == null || type.IsAbstract || seen.Contains(type))
                    continue;

                bool allowed = (enableItem && TypeOfItem.IsAssignableFrom(type))
                    || (enableMobile && TypeOfMobile.IsAssignableFrom(type));

                if (!allowed)
                    continue;

                if (needle.Length > 0 && type.Name.ToLower().IndexOf(needle) < 0)
                    continue;

                if (HasConstructableParameterlessCtor(type))
                {
                    seen.Add(type);
                    results.Add(type);
                }
            }
        }

        private static bool HasConstructableParameterlessCtor(Type type)
        {
            ConstructorInfo[] ctors = type.GetConstructors();
            for (int i = 0; i < ctors.Length; i++)
            {
                if (ctors[i].GetParameters().Length == 0 && ctors[i].IsDefined(typeof(ConstructableAttribute), false))
                    return true;
            }

            return false;
        }

        #endregion

        #region Response & Target

        public override void OnResponse(NetState sender, RelayInfo info)
        {
            Mobile from = sender.Mobile;
            bool useItem = info.IsSwitched(CheckItem);
            bool useMobile = info.IsSwitched(CheckMobile);

            if (info.ButtonID == ButtonCloseOrEnter)
            {
                TextRelay enterRelay = info.GetTextEntry(EntryKeyword);
                if (enterRelay != null && enterRelay.Text != m_SearchString)
                    ExecuteSearch(from, enterRelay.Text, useItem, useMobile);

                return;
            }

            switch (info.ButtonID)
            {
                case ButtonSearch:
                    {
                        TextRelay relay = info.GetTextEntry(EntryKeyword);
                        string keyword = relay != null ? relay.Text : m_SearchString;
                        ExecuteSearch(from, keyword, useItem, useMobile);
                        break;
                    }
                case ButtonPrevPage:
                    {
                        GoToPage(from, m_Page - 1, useItem, useMobile);
                        break;
                    }
                case ButtonNextPage:
                    {
                        GoToPage(from, m_Page + 1, useItem, useMobile);
                        break;
                    }
                case ButtonGoPage:
                    {
                        TextRelay pageRelay = info.GetTextEntry(EntryPage);
                        string rawPage = pageRelay != null ? pageRelay.Text.Trim() : String.Empty;
                        int targetPageNumber;

                        if (!Int32.TryParse(rawPage, out targetPageNumber))
                        {
                            from.SendMessage("Please enter a valid page number.");
                            from.SendGump(new AddGump(from, m_SearchString, m_Page, m_SearchResults, m_ExplicitSearch, useItem, useMobile));
                            return;
                        }

                        GoToPage(from, targetPageNumber - 1, useItem, useMobile);
                        break;
                    }
                default:
                    {
                        int index = info.ButtonID - ButtonResultBase;
                        if (index >= 0 && index < m_SearchResults.Length)
                        {
                            from.SendMessage("Where do you wish to place this object? <ESC> to cancel.");
                            from.Target = new InternalTarget(m_SearchResults[index], m_SearchResults, m_SearchString, m_Page, m_ExplicitSearch, useItem, useMobile);
                        }
                        break;
                    }
            }
        }

        private void GoToPage(Mobile from, int targetPage, bool useItem, bool useMobile)
        {
            int totalPages = GetTotalPages();
            int clamped = Math.Max(0, Math.Min(targetPage, totalPages - 1));

            from.SendGump(new AddGump(from, m_SearchString, clamped, m_SearchResults, m_ExplicitSearch, useItem, useMobile));
        }

        private void ExecuteSearch(Mobile from, string rawKeyword, bool useItem, bool useMobile)
        {
            string keyword = (rawKeyword ?? String.Empty).Trim();

            if (keyword.Length < KeywordMinLength)
            {
                from.SendMessage("Invalid search string.");
                from.SendGump(new AddGump(from, keyword, m_Page, m_SearchResults, false, useItem, useMobile));
                return;
            }

            if (!useItem && !useMobile)
            {
                from.SendMessage("Please select at least Item or Mobile.");
                from.SendGump(new AddGump(from, keyword, 0, Type.EmptyTypes, true, false, false));
                return;
            }

            Type[] results = SearchTypes(keyword, useItem, useMobile);
            from.SendGump(new AddGump(from, keyword, 0, results, true, useItem, useMobile));
        }

        public class InternalTarget : Target
        {
            private readonly Type m_Type;
            private readonly Type[] m_SearchResults;
            private readonly string m_SearchString;
            private readonly int m_Page;
            private readonly bool m_ExplicitSearch;
            private readonly bool m_EnableItem;
            private readonly bool m_EnableMobile;

            public InternalTarget(
                Type type,
                Type[] searchResults,
                string searchString,
                int page,
                bool explicitSearch,
                bool enableItem,
                bool enableMobile)
                : base(-1, true, TargetFlags.None)
            {
                m_Type = type;
                m_SearchResults = searchResults;
                m_SearchString = searchString;
                m_Page = page;
                m_ExplicitSearch = explicitSearch;
                m_EnableItem = enableItem;
                m_EnableMobile = enableMobile;
            }

            protected override void OnTarget(Mobile from, object targeted)
            {
                IPoint3D p = targeted as IPoint3D;
                if (p == null)
                    return;

                if (p is Item)
                    p = ((Item)p).GetWorldTop();
                else if (p is Mobile)
                    p = ((Mobile)p).Location;

                Point3D loc = new Point3D(p);
                Server.Commands.Add.Invoke(from, loc, loc, new string[] { m_Type.Name });

                from.Target = new InternalTarget(m_Type, m_SearchResults, m_SearchString, m_Page, m_ExplicitSearch, m_EnableItem, m_EnableMobile);
            }

            protected override void OnTargetCancel(Mobile from, TargetCancelType cancelType)
            {
                if (cancelType == TargetCancelType.Canceled)
                    from.SendGump(new AddGump(from, m_SearchString, m_Page, m_SearchResults, m_ExplicitSearch, m_EnableItem, m_EnableMobile));
            }
        }

        #endregion
    }
}