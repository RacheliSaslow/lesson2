using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace practy2
{
    public class HtmlHelper
    {
        private static HtmlHelper _instance;
        private static readonly object _lock = new object();

        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }

        private HtmlHelper()
        {
            LoadTags();
        }

        public static HtmlHelper Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new HtmlHelper();
                    }
                    return _instance;
                }
            }
        }

        private void LoadTags()
        {
            AllTags = LoadJsonData("all_tags.json");
            SelfClosingTags = LoadJsonData("self_closing_tags.json");
        }

        private string[] LoadJsonData(string fileName)
        {
            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<string[]>(json);
        }
    }


}

