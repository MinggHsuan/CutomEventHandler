using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReactiveXPratice
{
    internal class Observer<T>
    {
        public Action<T> next;
        public Action<string> error;
        public Action<T> completed;

        public Observer(Action<T> next)
        {
            this.next = next;
        }
        public Observer(Action<T> next, Action<string> error, Action<T> completed)
        {
            this.next = next;
            this.error = error;
            this.completed = completed;
        }
        public void OnNext(T data)
        {
            next(data);
        }
        public void OnError(string error)
        {
            MessageBox.Show(error);
        }
        //public void OnCompleted(T data)
        //{
        //    next(data);
        //}
    }
}
