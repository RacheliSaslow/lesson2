using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace practy2
{
    internal class HtmlParser
    {
        public List<string> ParseHtml(string html)
        {
            // Regular Expression לחיפוש תגיות HTML
            string pattern = @"<[^>]+>";
            var matches = Regex.Matches(html, pattern);

            List<string> tags = new List<string>();

            foreach (Match match in matches)
            {
                string tag = match.Value.Trim();
                // הוסף את התג לרשימה רק אם הוא לא ריק
                if (!string.IsNullOrWhiteSpace(tag))
                {
                    tags.Add(tag);
                }
            }

            return tags;
        }
    }
}
