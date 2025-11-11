using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace practy2
{
    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new List<string>();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector FromQueryString(string queryString)
        {
            var levels = queryString.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();
            Selector current = root;

            foreach (var level in levels)
            {
                var parts = level.Split(new[] { '#', '.' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    // עדכון TagName אם החלק הראשון הוא תגית חוקית
                    if (IsValidHtmlTag(parts[0]))
                    {
                        current.TagName = parts[0];
                    }

                    // עדכון Id אם יש חלק עם תחילית #
                    if (level.Contains("#"))
                    {
                        current.Id = parts[1];
                    }

                    // עדכון Classes אם יש חלקים עם תחילית .
                    for (int i = 2; i < parts.Length; i++)
                    {
                        current.Classes.Add(parts[i]);
                    }

                    // יצירת אובייקט Selector חדש והוספתו כבן
                    current.Child = new Selector { Parent = current };
                    current = current.Child;
                }
            }

            return root;
        }

        private static bool IsValidHtmlTag(string tagName)
        {
            // פונקציה פשוטה לבדוק אם התגית חוקית
            // כאן ניתן להרחיב את הרשימה לפי הצורך
            var validTags = new HashSet<string>
        {
            "div", "span", "p", "a", "ul", "li", "h1", "h2", "h3", "h4", "h5", "h6"
        };
            return validTags.Contains(tagName);
        }
    }
}
