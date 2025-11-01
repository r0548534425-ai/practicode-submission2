using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace htmi_serailizer
{
    internal class HtmlParser
    {
        private static readonly Regex attrRegex = new Regex(@"(\w+)\s*=\s*[""']([^""']+)[""']", RegexOptions.Compiled);

        public static HtmlElement Parse(List<string> tagStrings)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement current = root;

            foreach (var str in tagStrings)
            {
                string trimmed = str.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (trimmed.StartsWith("</"))
                {
                    current = current.Parent ?? root;
                    continue;
                }

                if (!trimmed.StartsWith("<"))
                {
                    current.InnerHtml += trimmed;
                    continue;
                }

                bool selfClosing = trimmed.EndsWith("/>") || false; // פשוטי לבדיקה

                HtmlElement elem = new HtmlElement();
                elem.Name = GetTagName(trimmed);

                var matches = attrRegex.Matches(trimmed);
                foreach (Match match in matches)
                {
                    string key = match.Groups[1].Value;
                    string value = match.Groups[2].Value;
                    elem.Attributes.Add($"{key}={value}");

                    if (key == "id") elem.Id = value;
                    if (key == "class") elem.Classes = value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
                }

                elem.Parent = current;
                current.Children.Add(elem);

                if (!selfClosing) current = elem;
            }

            return root;
        }

        private static string GetTagName(string tag)
        {
            return tag.Trim('<', '>', '/').Split(' ')[0];
        }
    }
}
