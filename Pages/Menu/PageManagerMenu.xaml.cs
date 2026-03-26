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

namespace intfc.Pages.Menu
{
    /// <summary>
    /// Логика взаимодействия для PageManagerMenu.xaml
    /// </summary>
    public partial class PageManagerMenu : Page
    {
        public PageManagerMenu()
        {
            InitializeComponent();
            Hello.Text = "Здравствуйте, " + MainWindow.Login + "!";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Classes.AppFrame.frameMain.Navigate(new Pages.Accounts.PageLogin());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Classes.AppFrame.frameMain.Navigate(new Pages.Sales.PageSales());
        }
    }
}
