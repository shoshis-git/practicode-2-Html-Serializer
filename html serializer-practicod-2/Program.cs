
using html_serializer_practicod_2;
using System.Text.RegularExpressions;
async Task<string> LoadAsync(string url)
{
    using HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode();
    return await response.Content.ReadAsStringAsync();
}
Console.WriteLine("Hello, World!");

var html = await LoadAsync("https://learn.malkabruk.co.il"); 

var tokens = Regex.Split(html, @"(<[^>]+>)")
    .Where(t => !string.IsNullOrWhiteSpace(t))
    .ToList();

var treeBuilder = new HtmlTreeBuilder();
var root = treeBuilder.BuildTree(tokens);

var sel = Selector.Parse("div .example");
var results = root.Find(sel);

Console.WriteLine($"Found {results.Count()} elements ✅");
