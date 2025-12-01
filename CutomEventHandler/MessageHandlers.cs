using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CutomEventHandler
{
    internal class MessageHandlers
    {
        public static XuanEventHandler<string> FoundMessageHandler = new XuanEventHandler<string>();
        public static XuanEventHandler<string> ExpandSearchHandler = new XuanEventHandler<string>();
        public static XuanEventHandler<string> NotFoundMessageHandler = new XuanEventHandler<string>();

        public static void NotFoundNotify(string message)
        {
            NotFoundMessageHandler.Notify(message);
        }
        public static void FoundNotify(string message)
        {
            FoundMessageHandler.Notify(message);
        }
        public static void ExpandSearchNotify(string message)
        {
            ExpandSearchHandler.Notify(message);
        }
    }
}
