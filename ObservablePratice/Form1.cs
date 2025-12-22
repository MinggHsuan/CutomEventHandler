using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ObservablePratice
{
    internal partial class Form1 : Form
    {
        Subject<Coordinate> subject = new Subject<Coordinate>();

        internal Form1()
        {
            InitializeComponent();
            Subscription<Coordinate> subscription1 = subject.Subscribe(
                  next => { MessageBox.Show($"Niko拿到了X座標:{next.X}跟拿到了Y座標{next.Y}"); });
            subscription1.UnSubscribe();
            Subscription<Coordinate> subscription2 = subject.Subscribe(
                  next =>
                  {
                      List<Coordinate> list = null;
                      list.Add(new Coordinate(1, 1));
                      MessageBox.Show($"Leo拿到了X座標:{next.X}跟拿到了Y座標{next.Y}");
                  },
                  error => { MessageBox.Show(error); },
                  complete => { MessageBox.Show(complete.ToString()); });
            subscription2.UnSubscribe();
            Subscription<Coordinate> subscription3 = subject.Subscribe(
                  next => { MessageBox.Show($"Xuan拿到了X座標:{next.X}跟拿到了Y座標{next.Y}"); },
                  error => { MessageBox.Show(error); },
                  complete => { MessageBox.Show(complete.ToString()); });
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            Coordinate data = new Coordinate(e.X, e.Y);
            subject.Next(data);
        }
    }
}
