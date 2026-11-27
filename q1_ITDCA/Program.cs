using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace q1_ITDCA
{
    public class Program
    {
        static void Main(string[] args)
        {

            //var web = new q1_OmpStack<q1_HistoryEntry>();
            q1_OmpStack<q1_HistoryEntry> web = new q1_OmpStack<q1_HistoryEntry>();

            Console.WriteLine("Is the stack empty? " + web.IsEmpty());

            web.Push(new q1_HistoryEntry { url = "https://www.example.com", pageTitle = "Example Page", visitTime = "06:52" });
            web.Push(new q1_HistoryEntry { url = "https://www.google.com", pageTitle = "Google Search", visitTime = "08:00" });
            web.Push(new q1_HistoryEntry { url = "https://www.github.com", pageTitle = "GitHub", visitTime = "08:05" });
            web.Push(new q1_HistoryEntry { url = "https://stackoverflow.com", pageTitle = "Stack Overflow", visitTime = "08:12" });
            web.Push(new q1_HistoryEntry { url = "https://docs.microsoft.com", pageTitle = "Microsoft Docs", visitTime = "08:20" });
            web.Push(new q1_HistoryEntry { url = "https://www.w3schools.com", pageTitle = "W3Schools", visitTime = "08:31" });
            web.Push(new q1_HistoryEntry { url = "https://leetcode.com", pageTitle = "LeetCode", visitTime = "08:45" });
            web.Push(new q1_HistoryEntry { url = "https://www.reddit.com", pageTitle = "Reddit", visitTime = "09:00" });
            web.Push(new q1_HistoryEntry { url = "https://www.youtube.com", pageTitle = "YouTube", visitTime = "09:15" });
            web.Push(new q1_HistoryEntry { url = "https://www.codewars.com", pageTitle = "Codewars", visitTime = "09:45" });
            web.Push(new q1_HistoryEntry{ url = "https://www.ompha.com", pageTitle = "Ompha", visitTime = "20:00" });
            web.Push(new q1_HistoryEntry { url = "https://www.mphuma.com", pageTitle = "Mphuma", visitTime = "07:00" });


            Console.WriteLine("The top element is: " + web.Peek().url + " - " + web.Peek().pageTitle + " - " + web.Peek().visitTime);
            web.Pop();
            Console.WriteLine("The top element is: " + web.Peek().url + " - " + web.Peek().pageTitle + " - " + web.Peek().visitTime);
            Console.WriteLine("The size of the stack is: " + web.Size());
            Console.WriteLine("Is the stack empty? " + web.IsEmpty());


           

        }
    }
}
