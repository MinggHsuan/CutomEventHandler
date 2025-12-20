using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObservablePratice
{
    public class Subscription<T>
    {
        public Subject<T> subject;
        public Observer<T> observer;
        public Subscription(Subject<T> subject, Observer<T> observer)
        {
            this.subject = subject;
            this.observer = observer;
        }
        public void UnSubscribe()
        {
            subject.UnSubscribe(observer);
        }
    }
}
