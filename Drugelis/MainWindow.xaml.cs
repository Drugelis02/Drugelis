using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Drugelis
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
        }
        private double frstnm;
        private double scndnm;
        private double result;
        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            result = frstnm + scndnm;
            Rslt.Text = result.ToString();
            znak.Text = "+";
        }
        private void Minus_Click(object sender, RoutedEventArgs e)
        {

            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            result = frstnm - scndnm;
            Rslt.Text = result.ToString();
            znak.Text = "-";
        }
        private void umnosh_Click(object sender, RoutedEventArgs e)
        {

            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            result = frstnm * scndnm;
            Rslt.Text = result.ToString();
            znak.Text = "*";
        }
        private void del_Click(object sender, RoutedEventArgs e)
        {

            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            znak.Text = "/";
            switch (scndnm)
            {
                case 0:
                    Rslt.Text = "/0 запрещено";
                    break;

                default: result = frstnm / scndnm; Rslt.Text = result.ToString(); break;
            }

        }
        private void step_Click(object sender, RoutedEventArgs e)
        {
            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            result = Math.Pow(frstnm, scndnm);
            Rslt.Text = result.ToString();
            znak.Text = "^";
        }
        private void kor_Click(object sender, RoutedEventArgs e)
        {
            frstnm = Convert.ToDouble(Frst.Text);
            scndnm = Convert.ToDouble(Scnd.Text);
            result = Math.Pow(frstnm, 1 / scndnm);
            Rslt.Text = result.ToString();
            znak.Text = "Корень";
        }
    }
}
