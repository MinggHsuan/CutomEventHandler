using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ObservablePratice
{
    public class Subject<T>
    {
        List<Observer<T>> list = new List<Observer<T>>();
        public Subscription<T> Subscribe(Action<T> next)
        {
            Subscription<T> sub = new Subscription<T>(this, new Observer<T>(next));
            list.Add(sub.observer);
            return sub;
        }
        public Subscription<T> Subscribe(Action<T> next, Action<string> error, Action<T> completed)
        {
            Subscription<T> sub = new Subscription<T>(this, new Observer<T>(next, error, completed));
            list.Add(sub.observer);
            return sub;
        }

        public void UnSubscribe(Observer<T> observer)
        {
            list.Remove(observer);
        }



        public void Next(T data)
        {
            foreach (var observer in list)
            {
                try
                {
                    observer.OnNext(data);
                }
                catch (Exception ex)
                {
                    observer.error(ex.Message);
                }

            }
        }

    }
}
