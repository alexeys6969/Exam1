namespace Common
{
    public class News
    {
        public string Name { get; set; }
        public string Tag { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public News(string Name, string Tag, DateTime Date, string Src)
        {
            this.Name = Name;
            this.Tag = Tag;
            this.Date = Date;
            this.Src = Src;
        }
    }
}
