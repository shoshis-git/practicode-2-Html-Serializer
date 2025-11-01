using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace html_serializer_practicod_2
{
    public class Selector
    {
       


    
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();

        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            var levels = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Selector root = null;
            Selector current = null;

            foreach (var lvl in levels)
            {
                var sel = new Selector();
                var parts = Regex.Split(lvl, @"(?=[#.])");

                foreach (var part in parts)
                {
                    if (part.StartsWith("#"))
                        sel.Id = part[1..];
                    else if (part.StartsWith("."))
                        sel.Classes.Add(part[1..]);
                    else if (HtmlHelper.Instance.IsTag(part))
                        sel.TagName = part;
                }

                if (root == null)
                    root = sel;
                else
                {
                    current.Child = sel;
                    sel.Parent = current;
                }
                current = sel;
            }
            return root;
        }
    }

}

