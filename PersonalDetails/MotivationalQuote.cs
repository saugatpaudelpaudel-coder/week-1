using System.Security.Cryptography.X509Certificates;

namespace PersonalDetails
{
    public class MotivationalQuote
    {
        private string quote;

        public MotivationalQuote(string quote)
        {
            this.quote = quote;
        }

        public void PrintQuote()
        {
            Console.WriteLine("========== Quote of the Day ==========");
            Console.WriteLine("\"" + quote + "\"");
        }
    }
}
