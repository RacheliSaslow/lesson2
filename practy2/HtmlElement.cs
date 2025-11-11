using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practy2
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<KeyValuePair<string, string>> Attributes { get; set; } // רשימה של מאפיינים (שם, ערך)
        public List<string> Classes { get; set; } // רשימה של מחלקות
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; } // הורה
        public List<HtmlElement> Children { get; set; } // רשימה של ילדים

        public HtmlElement()
        {
            Attributes = new List<KeyValuePair<string, string>>();
            Classes = new List<string>();
            Children = new List<HtmlElement>();
        }

        // שיטה להוספת ילד
        public void AddChild(HtmlElement child)
        {
            child.Parent = this;
            Children.Add(child);
        }

        public HashSet<HtmlElement> QuerySelector(string selector)
        {
            var selectors = selector.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return QuerySelectorRecursive(selectors, 0);
        }

        private HashSet<HtmlElement> QuerySelectorRecursive(string[] selectors, int index)
        {
            if (index >= selectors.Length)
            {
                return new HashSet<HtmlElement> { this };
            }

            var currentSelector = selectors[index];
            var results = new HashSet<HtmlElement>();

            // חיפוש לפי שם תגית
            if (currentSelector.StartsWith("#"))
            {
                string id = currentSelector.Substring(1);
                if (Id == id)
                {
                    results.UnionWith(FindChildren(selectors, index + 1));
                }
            }
            else if (currentSelector.StartsWith("."))
            {
                string className = currentSelector.Substring(1);
                if (Classes.Contains(className))
                {
                    results.UnionWith(FindChildren(selectors, index + 1));
                }
            }
            else
            {
                if (Name == currentSelector)
                {
                    results.UnionWith(FindChildren(selectors, index + 1));
                }
            }

            return results;
        }

        private HashSet<HtmlElement> FindChildren(string[] selectors, int index)
        {
            var results = new HashSet<HtmlElement>();

            foreach (var child in Children)
            {
                results.UnionWith(child.QuerySelectorRecursive(selectors, index));
            }

            return results;
        }

        public IEnumerable<HtmlElement> Descendants()
        {
            var queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current;

                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        // פונקציה לריצה על כל האבות
        public IEnumerable<HtmlElement> Ancestors()
        {
            var current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

        // פונקציה לחיפוש אלמנטים בעץ לפי Selector
        public HashSet<HtmlElement> FindElementsBySelector(Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindElementsBySelectorRecursive(this, selector, results);
            return results;
        }

        private void FindElementsBySelectorRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            // חיפוש בצאצאים של האלמנט הנוכחי
            var descendants = element.Descendants();
            var matchingElements = new List<HtmlElement>();

            foreach (var child in descendants)
            {
                bool matches = true;
                if (!string.IsNullOrEmpty(selector.Id) && child.Id != selector.Id)
                {
                    matches = false;
                }
                if (selector.Classes.Count > 0 && !selector.Classes.TrueForAll(c => child.Classes.Contains(c)))
                {
                    matches = false;
                }
                if (!string.IsNullOrEmpty(selector.TagName) && child.Name != selector.TagName)
                {
                    matches = false;
                }

                if (matches)
                {
                    matchingElements.Add(child);
                }
            }

            // אם הגעת לסלקטור האחרון, הוספת את התוצאות
            if (selector.Child == null)
            {
                foreach (var match in matchingElements)
                {
                    results.Add(match); // הוספה ל-HashSet
                }
            }
            else
            {
                // ריצה על הסלקטורים הבאים
                foreach (var match in matchingElements)
                {
                    FindElementsBySelectorRecursive(match, selector.Child, results);
                }
            }
        }
    }

}
