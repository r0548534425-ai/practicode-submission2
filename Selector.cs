using System;
using System.Collections.Generic;
using System.Linq;

namespace htmi_serailizer
{
    internal class Selector
    {
        public string TagName { get; set; } = "";
        public string Id { get; set; } = "";
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        // מחלקה סטטית שמפרקת מחרוזת ל-Selector
        public static Selector Parse(string query)
        {
            var root = new Selector();
            var current = root;

            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (var level in levels)
            {
                var sel = new Selector();
                int i = 0;

                while (i < level.Length)
                {
                    if (level[i] == '#')
                    {
                        i++;
                        int start = i;
                        while (i < level.Length && level[i] != '.' && level[i] != '#') i++;
                        sel.Id = level[start..i];
                    }
                    else if (level[i] == '.')
                    {
                        i++;
                        int start = i;
                        while (i < level.Length && level[i] != '.' && level[i] != '#') i++;
                        sel.Classes.Add(level[start..i]);
                    }
                    else
                    {
                        int start = i;
                        while (i < level.Length && level[i] != '#' && level[i] != '.') i++;
                        sel.TagName = level[start..i];
                    }
                }

                sel.Parent = current;
                current.Child = sel;
                current = sel;
            }

            return root.Child ?? root;
        }
    }
}
