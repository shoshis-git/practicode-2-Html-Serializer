using html_serializer_practicod_2;
using System.Text.RegularExpressions;

public class HtmlTreeBuilder
{
    private static readonly Regex attrRegex =
        new(@"(\w+)\s*=\s*""([^""]*)""");

    public HtmlElement BuildTree(List<string> tokens)
    {
        HtmlElement root = new HtmlElement { Name = "html" };
        HtmlElement current = root;
        Stack<HtmlElement> stack = new();
        stack.Push(root);

        foreach (var token in tokens)
        {
            if (!token.StartsWith("<"))
            {
                current.InnerHtml += token.Trim();
                continue;
            }

            var tag = token.Trim('<', '>', ' ').Trim();
            bool isClosing = tag.StartsWith("/");

            // ✅ תג סגירה
            if (isClosing)
            {
                var tagName = tag.TrimStart('/');

                if (stack.Count > 1 &&
                    stack.Peek().Name.Equals(tagName, StringComparison.OrdinalIgnoreCase))
                {
                    stack.Pop();
                    current = stack.Peek();
                }
                else
                {
                    // תג סגירה לא תואם → התעלמות בטוחה
                    continue;
                }

                continue;
            }

            // ✅ תג פתיחה
            var split = tag.Split(' ', 2);
            var tagNameOpen = split[0];

            if (!HtmlHelper.Instance.IsTag(tagNameOpen))
            {
                // תג לא חוקי → דילוג
                continue;
            }

            var elem = new HtmlElement
            {
                Name = tagNameOpen,
                Parent = current
            };
            current.Children.Add(elem);

            if (split.Length > 1)
                ParseAttributes(split[1], elem);

            bool selfClosing = tag.EndsWith("/") ||
                               HtmlHelper.Instance.IsVoidTag(tagNameOpen);

            if (!selfClosing)
            {
                current = elem;
                stack.Push(elem);
            }
        }

        // ✅ בסוף — החזרת root אמיתי (אם תקין)
        while (stack.Count > 1)
            stack.Pop();

        return stack.Peek();
    }

    private void ParseAttributes(string part, HtmlElement elem)
    {
        var matches = attrRegex.Matches(part);
        foreach (Match m in matches)
        {
            string key = m.Groups[1].Value;
            string val = m.Groups[2].Value;
            elem.Attributes[key] = val;

            if (key == "id")
                elem.Id = val;
            if (key == "class")
                elem.Classes = val.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}
