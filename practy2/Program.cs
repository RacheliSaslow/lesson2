namespace practy2
{
    internal class Program
    {
        public static async Task<string> Load(string url)
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync(url);
            var html = await response.Content.ReadAsStringAsync();
            return html;
        }
        static void Main(string[] args)
        {
            HtmlParser parser = new HtmlParser();
            //פונקציה זו מחזירה לי את דף ה - html של האתר המבוקש
           Task<string> html = Load("/////");//קריאה לכתובת אתר שאותו אני רוצה לסרוק

            //Regular Expression
            //כאן יש להכניס את המחרוזת שחזרה מהפונקציה load
            List<string> tags = parser.ParseHtml("html");
        }
    }
}
