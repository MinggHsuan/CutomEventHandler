using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPatternPractice
{
    internal class GoatMilkFactory : ISubject
    {
        List<IObserver> list = new List<IObserver>();
        public static GoatMilkFactory operator +(GoatMilkFactory goatMilkFactory, IObserver observer)
        {
            if (observer != null)
            {
                goatMilkFactory.RegisterObserver(observer);
            }
            return goatMilkFactory;
        }
        public static GoatMilkFactory operator -(GoatMilkFactory goatMilkFactory, IObserver observer)
        {
            if (observer != null)
            {
                goatMilkFactory.RemoveObserver(observer);
            }
            return goatMilkFactory;
        }
        public void RegisterObserver(IObserver observer)
        {
            list.Add(observer);
        }
        public void RemoveObserver(IObserver observer)
        {
            if (list.Count > 0)
            {
                list.Remove(observer);
            }
        }
        //public void AddSubscribers(IObserver observer)
        //{
        //    RegisterObserver(observer);
        //}
        //public void RemoveSubscribers(IObserver observer)
        //{
        //    RemoveObserver(observer);
        //}
        public void Notify(string message)
        {
            foreach (var item in list)
            {
                item.Update(message);
            }
        }
        public void SendGoatMilk(string message)
        {
            Console.WriteLine("發羊奶......");
            Notify(message);
        }
    }
}
