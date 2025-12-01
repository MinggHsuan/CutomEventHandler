using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CutomEventHandler
{
    internal class FindPerson
    {
        public void Find(string name)
        {
            Random random = new Random();
            int number = random.Next(0, 101);
            if (number >= 30)
            {
                Console.WriteLine("搜索中···請稍後···");
                Thread.Sleep(3000);
                MessageHandlers.FoundNotify($"Hi,{name}最近過得好嗎?");
            }
            else
            {
                MessageHandlers.NotFoundNotify($"無法聯絡到{name}");
            }

        }
    }
}
