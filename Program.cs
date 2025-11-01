using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace htmi_serailizer
{
    internal class Program
    {
        static async Task Main()
        {
            string url = "https://www.w3schools.com/html/html_examples.asp";
            string html = await Load(url);

            Console.WriteLine($"HTML שהתקבל: {html.Substring(0, Math.Min(html.Length, 500))}...");

            var matches = Regex.Matches(html, "<.*?>");
            var tags = matches.Select(m => m.Value.Trim()).Where(t => !string.IsNullOrWhiteSpace(t)).ToList();

            Console.WriteLine($"\nסך התגיות שנמצאו: {tags.Count}");

            HtmlElement root = HtmlParser.Parse(tags);

            Console.WriteLine($"\nשורש העץ: {root}");
            var selector = Selector.Parse("a");

            Console.WriteLine($"\nסלקטור שנוצר: TagName={selector.TagName}, Id={selector.Id}, Classes={string.Join(",", selector.Classes)}");

            var found = root.Find(selector);
            Console.WriteLine($"\nסך האלמנטים שמצאנו: {found.Count}");
            foreach (var f in found)
                Console.WriteLine(f);
        }

        static async Task<string> Load(string url)
        {
            using HttpClient client = new HttpClient();
            var response = await client.GetAsync(url);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
