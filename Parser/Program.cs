using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Timers;

namespace Exam
{
    public class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        static string Url = "https://perm-300.ru/novosti/";
        public static List<News> NewsList = new List<News>();

        public static string DebugFile = "debug.txt";
        static Stream StreamFile = File.Create(DebugFile);
        static TextWriterTraceListener WTL = new TextWriterTraceListener(StreamFile);

        static System.Timers.Timer Timer;
        static async Task Main(string[] args)
        {
            Trace.Listeners.Add(WTL);
            Trace.AutoFlush = true;
            Console.Write("Укажите частоту обновления контента: ");
            string timeUpdate = Console.ReadLine();
            if (!String.IsNullOrEmpty(timeUpdate))
                TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.Write("Укажите месяц для парсинга: ");
            string period = Console.ReadLine();
            if (!String.IsNullOrEmpty(period))
                Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate * 1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
            Trace.Flush();
        }

        private static void TimerTick(object sender, ElapsedEventArgs e) => SyncGetContent();


        public static async void SyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }

        public static async Task<string> GetContent()
        {
            Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": выполнение запроса");
            try
            {
                WebRequest request = WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    string Content = new StreamReader(response.GetResponseStream()).ReadToEnd();
                    Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": контент получен");
                    return Content;
                }
            } catch (Exception e)
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": ошибка при получении контента: " + e.Message);
                return null;
            }
        }

        public static void ParseContent(string Content)
        {
            try
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": парсинг контента");
                NewsList.Clear();
                
                var html = new HtmlDocument();
                html.LoadHtml(Content);
                var Document = html.DocumentNode;
                HtmlNodeCollection ContentNews = Document.SelectNodes("*//*[@class='new2']");

                foreach(var ContentNew in ContentNews)
                {
                    string Tag = ContentNew.SelectSingleNode(".//*[@class='new2tags']").InnerText;
                    string Name = ContentNew.SelectSingleNode(".//*[@class='new2title']").InnerText;
                    string Date = ContentNew.SelectSingleNode(".//*[@class='new2date']").InnerText;
                    string Src = ContentNew.GetAttributeValue("href", "");

                    DateTime DateNew = DateTime.Parse(Date);

                    if (DateNew.Month != Month) continue;

                    NewsList.Add(new News(Name, Tag, DateNew, Src));
                }
            }
            catch(Exception e)
            {
                Trace.WriteLine(DateTime.Now.ToString("HH:mm:ss dd.MM.yyyy") + ": ошибка при парсинге контента: " + e.Message);
            }
        }
    } 
}
