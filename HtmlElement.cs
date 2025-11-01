using System;
using System.Collections.Generic;
using System.Linq;

namespace htmi_serailizer
{
    internal class HtmlElement
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public List<string> Attributes { get; set; } = new List<string>();
        public List<string> Classes { get; set; } = new List<string>();
        public string InnerHtml { get; set; } = "";
        public HtmlElement Parent { get; set; } = null;
        public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();

        // מחזירה את כל הצאצאים (Descendants)
        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
                if (current != this) // לא מחזירים את השורש עצמו
                    yield return current;
            }
        }

        // מחזירה את כל האבות (Ancestors)
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        // פונקציית Find לפי Selector
        public List<HtmlElement> Find(Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindRecursive(this, selector, results);
            return results.ToList();
        }

        private void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            foreach (var desc in element.Descendants())
            {
                if (Matches(desc, selector))
                {
                    if (selector.Child != null)
                        FindRecursive(desc, selector.Child, results);
                    else
                        results.Add(desc); // סוף העץ – מוסיפים
                }
            }
        }

        private bool Matches(HtmlElement element, Selector selector)
        {
            bool tagMatch = string.IsNullOrEmpty(selector.TagName) || element.Name.Equals(selector.TagName, StringComparison.OrdinalIgnoreCase);
            bool idMatch = string.IsNullOrEmpty(selector.Id) || element.Id == selector.Id;
            bool classMatch = selector.Classes.All(c => element.Classes.Contains(c));
            return tagMatch && idMatch && classMatch;
        }

        public override string ToString()
        {
            return $"<{Name}> Id:{Id}, Attrs:{Attributes.Count}, Classes:{Classes.Count}, Children:{Children.Count}";
        }
    }
}
