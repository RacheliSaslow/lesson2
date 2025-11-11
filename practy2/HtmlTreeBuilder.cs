using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace practy2
{
    internal class HtmlTreeBuilder
    {
        private HashSet<string> selfClosingTags;
        private HashSet<string> allTags;

        public HtmlTreeBuilder(HashSet<string> selfClosing, HashSet<string> all)
        {
            selfClosingTags = selfClosing;
            allTags = all;
        }

        public HtmlElement BuildTree(List<string> htmlStrings)
        {
            HtmlElement root = new HtmlElement { Name = "root" };
            HtmlElement currentElement = root;

            foreach (var htmlString in htmlStrings)
            {
                string[] parts = htmlString.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string tag = parts[0];

                if (tag == "html/")
                {
                    break; // סיום ה-html
                }

                if (tag.StartsWith("/"))
                {
                    // תגית סוגרת - עלי לרמה הקודמת
                    currentElement = currentElement.Parent;
                    continue;
                }

                // תגית פתוחה
                HtmlElement newElement = new HtmlElement();
                newElement.Name = tag;
                newElement.Parent = currentElement;

                // פרק את המחרוזת הנותרת לאטריביוטים
                string attributesString = string.Join(" ", parts, 1, parts.Length - 1);
                ParseAttributes(attributesString, newElement);

                // בדוק אם התגית סוגרת את עצמה
                if (attributesString.EndsWith("/") || selfClosingTags.Contains(tag))
                {
                    // השאר את currentElement כפי שהוא
                    currentElement.Children.Add(newElement);
                }
                else
                {
                    // הוסף את האלמנט החדש לרשימה של האב
                    currentElement.Children.Add(newElement);
                    currentElement = newElement; // עדכן את האלמנט הנוכחי
                }
            }

            return root;
        }

        private void ParseAttributes(string attributesString, HtmlElement element)
        {
            var regex = new Regex(@"(\w+)=(""([^""]*)""|'([^']*)'|(\S+))");
            var matches = regex.Matches(attributesString);

            foreach (Match match in matches)
            {
                string attrName = match.Groups[1].Value;
                string attrValue = match.Groups[3].Success ? match.Groups[3].Value :
                                   match.Groups[4].Success ? match.Groups[4].Value :
                                   match.Groups[5].Value;

                if (attrName.Equals("class", StringComparison.OrdinalIgnoreCase))
                {
                    element.Classes.AddRange(attrValue.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
                }
                else if (attrName.Equals("id", StringComparison.OrdinalIgnoreCase))
                {
                    element.Id = attrValue;
                }
            }
        }
    }
}
