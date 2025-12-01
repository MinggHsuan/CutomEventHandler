using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace CutomEventHandler
{
    internal class XuanEventHandler<T>
    {
        public List<Action<T>> Subscriber = new List<Action<T>>();
        public static XuanEventHandler<T> operator +(XuanEventHandler<T> handler, Action<T> action)
        {
            if (action != null)
            {
                handler.Subscriber.Add(action);
            }
            return handler;
        }
        public static XuanEventHandler<T> operator -(XuanEventHandler<T> handler, Action<T> action)
        {
            if (action != null)
            {
                handler.Subscriber.Remove(action);
            }
            return handler;
        }
        public void Notify(T message)
        {
            foreach (var action in Subscriber)
            {
                action(message);
            }
        }
        //public void AddSubscriber(Action<T> action)
        //{
        //    Subscriber.Add(action);
        //}
    }
}
