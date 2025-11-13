using DZ8.Peoplee;

namespace DZ8.Reportt
{
     public class Report
    {
        public string Text { get; set; }
        public DateTime CompletionDate { get; set; }
        public People Executor { get; set; }

        public Report(string text, DateTime completionDate, People executor)
        {
            Text = text;
            CompletionDate = completionDate;
            Executor = executor;
        }
    }
}
