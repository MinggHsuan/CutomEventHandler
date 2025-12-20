using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CutomEventHandler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // HW:
            // 1.將該類別改為泛型版本 (允許傳入各種不同的類型)
            // 2.研究定義一元(operator)表達式寫法, 讓AddSubscriber 允許支援 += 的寫法
            // ex: MessageHandlers.FoundMessageHandler.AddSubscriber(Found);
            // 會改為: MessageHandlers.FoundMessageHandler += Found

            //MessageHandlers.FoundMessageHandler.AddSubscriber(Found);
            //MessageHandlers.NotFoundMessageHandler.AddSubscriber(NotFound);
            //MessageHandlers.ExpandSearchHandler.AddSubscriber(Expand);
            MessageHandlers.FoundMessageHandler += Found;
            MessageHandlers.NotFoundMessageHandler += NotFound;
            MessageHandlers.ExpandSearchHandler += Expand;
            SayHello sayHello = new SayHello();
            sayHello.SayHi("Leo");

        }
        private static void Found(string e)
        {
            ContactPerson contactPerson = new ContactPerson();
            contactPerson.Contact(e);
            Console.WriteLine(e);
        }
        private static void NotFound(string e)
        {
            Console.WriteLine(e);
        }
        private static void Expand(string e)
        {
            FindPerson findPerson = new FindPerson();
            findPerson.Find(e);
        }
    }
}
