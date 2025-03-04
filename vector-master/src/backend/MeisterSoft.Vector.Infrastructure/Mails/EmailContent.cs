namespace MeisterSoft.Vector.Infrastructure.Mails
{
    public class EmailContent
    {
        public string[] Receivers { get; set; }
        public string Subject { get; set; }
        public string Text { get; set; }
    }
}