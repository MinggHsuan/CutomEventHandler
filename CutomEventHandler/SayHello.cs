using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CutomEventHandler
{
    internal class SayHello
    {
        public void SayHi(string name)
        {

            Random random = new Random();
            int number = random.Next(0, 101);
            if (number >= 80)
            {
                MessageHandlers.FoundNotify($"直接找到{name},Hi,{name}最近過得好嗎?");
            }
            else
            {
                Console.WriteLine($"目前{name}不在聯絡範圍內···正在擴大搜索中···");
                MessageHandlers.ExpandSearchNotify(name);
            }

        }
    }
}
