using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace html_serializer_practicod_2
{

    public static class HtmlQueryExtensions
    {
        public static IEnumerable<HtmlElement> Find(this HtmlElement root, Selector selector)
        {
            HashSet<HtmlElement> results = new();

            void Search(HtmlElement current, Selector sel)
            {
                var matched = current.Descendants()
                    .Where(e => Match(e, sel))
                    .ToList();

                if (sel.Child == null)
                {
                    foreach (var e in matched)
                        results.Add(e);
                }
                else
                {
                    foreach (var e in matched)
                        Search(e, sel.Child);
                }
            }

            Search(root, selector);
            return results;
        }

        private static bool Match(HtmlElement e, Selector s)
        {
            if (s.TagName != null && e.Name != s.TagName) return false;
            if (s.Id != null && s.Id != e.Id) return false;
            if (s.Classes.Any(c => !e.Classes.Contains(c))) return false;
            return true;
        }
    }
   
}
