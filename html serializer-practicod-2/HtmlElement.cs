public class HtmlElement
{
    public string Id { get; set; }
    public string Name { get; set; }
    public List<string> Classes { get; set; } = new();
    public Dictionary<string, string> Attributes { get; set; } = new();

    public HtmlElement Parent { get; set; }
    public List<HtmlElement> Children { get; set; } = new();

    public string InnerHtml { get; set; } = "";

    public IEnumerable<HtmlElement> Descendants()
    {
        Queue<HtmlElement> queue = new();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var c in current.Children)
                queue.Enqueue(c);
        }
    }

    public IEnumerable<HtmlElement> Ancestors()
    {
        var current = Parent;
        while (current != null)
        {
            yield return current;
            current = current.Parent;
        }
    }
}
