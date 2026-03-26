using intfc.ApplicationData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace intfc
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static string Login = "";
        public MainWindow()
        {
            InitializeComponent();
            AppConnect.mode10db = new InterfaceEntities();
            Classes.AppFrame.frameMain = FrmMain;
            FrmMain.Navigate(new Pages.Accounts.PageLogin());
        }
    }
}
