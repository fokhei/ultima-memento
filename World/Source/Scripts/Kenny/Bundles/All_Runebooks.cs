using System;
using Server.Items;

namespace Server.Dev.resources
{
    public class All_Runebooks : BaseBundle
    {
        private bool m_Opened;

        [CommandProperty(AccessLevel.GameMaster)]
        public bool Opened
        {
            get { return m_Opened; }
            set { m_Opened = value; }
        }

        [Constructable]
        public All_Runebooks()
        {
            m_Opened = false;
            Name = "Runebooks";
        }


     
        public override void Open(Mobile from)
        {
            if (!m_Opened)
            {

                var values = (OpenLocationType[])Enum.GetValues(typeof(OpenLocationType));
                var max = values.Length;

                Runebook townBook1 = new Runebook {  Description = "Towns 1 of 2", Hue = 68};
                Runebook townBook2 = new Runebook { Description = "Towns 2 of 2", Hue = 68 };
                Runebook dungeonBook1 = new Runebook { Description = "Dungeons 1 of 5", Hue = 38 };
                Runebook dungeonBook2 = new Runebook { Description = "Dungeons 2 of 5", Hue = 38 };
                Runebook dungeonBook3 = new Runebook { Description = "Dungeons 3 of 5", Hue = 38 };
                Runebook dungeonBook4 = new Runebook { Description = "Dungeons 4 of 5", Hue = 38 };
                Runebook dungeonBook5 = new Runebook { Description = "Dungeosn 5 of 5", Hue = 38 };
                Runebook otherBook1 = new Runebook { Description = "Others 1 of 2", Hue = 800 };
                Runebook otherBook2 = new Runebook { Description = "Others 2 of 2", Hue = 800 };

                for (int i = 0; i <= max; i++)
                {
                    RandomRune rune = new RandomRune((OpenLocationType)i);
                    RunebookEntry entry = new RunebookEntry(rune.Target, rune.TargetMap, rune.Description, null);
                    if (i <= 15)
                    {
                        townBook1.Entries.Add(entry);
                    }
                    else if (i <= 31)
                    {
                        townBook2.Entries.Add(entry);
                    }
                    else if (i <= 47)
                    {
                        dungeonBook1.Entries.Add(entry);
                    }
                    else if (i <= 63)
                    {
                        dungeonBook2.Entries.Add(entry);
                    }
                    else if (i <= 79)
                    {
                        dungeonBook3.Entries.Add(entry);
                    }
                    else if (i <= 95)
                    {
                        dungeonBook4.Entries.Add(entry);
                    }
                    else if (i <= 103)
                    {
                        dungeonBook5.Entries.Add(entry);
                    }
                    else if (i <= 119)
                    {
                        otherBook1.Entries.Add(entry);
                    }
                    else if (i <= 135)
                    {
                        otherBook2.Entries.Add(entry);
                    }

                    rune.Delete();
                 }


                DropItem(townBook1);
                DropItem(townBook2);
                DropItem(dungeonBook1);
                DropItem(dungeonBook2);
                DropItem(dungeonBook3);
                DropItem(dungeonBook4);
                DropItem(dungeonBook5);
                DropItem(otherBook1);
                DropItem(otherBook2);


                m_Opened = true;
            }

            base.Open(from);
        }

        public All_Runebooks(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(m_Opened);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            m_Opened = reader.ReadBool();
        }


    }
}