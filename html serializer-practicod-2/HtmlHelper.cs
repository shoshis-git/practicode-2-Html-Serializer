using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace html_serializer_practicod_2
{
    internal class HtmlHelper
    {
        


    
        private static HtmlHelper instance;
        public static HtmlHelper Instance => instance ??= new HtmlHelper();

        public string[] HtmlTags { get; }
        public string[] HtmlVoidTags { get; }

        private HtmlHelper()
        {
            HtmlTags = JsonSerializer.Deserialize<string[]>(
                File.ReadAllText("HtmlTags.json")
            );
            HtmlVoidTags = JsonSerializer.Deserialize<string[]>(
                File.ReadAllText("HtmlVoidTags.json")
            );
        }

        public bool IsTag(string tag) => HtmlTags.Contains(tag);
        public bool IsVoidTag(string tag) => HtmlVoidTags.Contains(tag);
    }

}

