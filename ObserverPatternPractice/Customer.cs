using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverPatternPractice
{
    internal class Customer : IObserver
    {
        public string Name { get; set; }
        public Customer(string name)
        {
            this.Name = name;
        }
        public void Update(string message)
        {
            Console.WriteLine($"{Name}收到{message}");
        }
    }
}
