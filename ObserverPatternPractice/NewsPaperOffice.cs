using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPatternPractice
{
    internal class NewsPaperOffice : ISubject
    {
        List<IObserver> list = new List<IObserver>();

        public static NewsPaperOffice operator +(NewsPaperOffice newsPaperOffice, IObserver observer)
        {
            if (observer != null)
            {
                newsPaperOffice.RegisterObserver(observer);
            }
            return newsPaperOffice;
        }
        public static NewsPaperOffice operator -(NewsPaperOffice newsPaperOffice, IObserver observer)
        {
            if (observer != null)
            {
                newsPaperOffice.RemoveObserver(observer);
            }
            return newsPaperOffice;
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
            foreach (var observer in list)
            {
                observer.Update(message);
            }
        }

        public void SendNewsPaper(string message)
        {
            Console.WriteLine("發報紙......");
            Notify(message);
        }
    }
}
