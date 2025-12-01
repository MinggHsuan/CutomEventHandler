using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPatternPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NewsPaperOffice Newspaper = new NewsPaperOffice();
            Customer PaperCustomer = new Customer("Jack");
            Newspaper += PaperCustomer;

            GoatMilkFactory Factory = new GoatMilkFactory();
            Customer GoatCustomer = new Customer("Leo");
            Factory += GoatCustomer;
            Factory += PaperCustomer;

            Newspaper.SendNewsPaper("第一天報紙");
            Factory.SendGoatMilk("第一天羊奶");
            Factory -= PaperCustomer;
            Factory.SendGoatMilk("第二天羊奶");

            Console.ReadKey();
        }
    }
}
