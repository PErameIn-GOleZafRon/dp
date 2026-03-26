using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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

namespace intfc.Pages.Accounts
{
    /// <summary>
    /// Логика взаимодействия для PageLogin.xaml
    /// </summary>
    public partial class PageLogin : Page
    {
        public PageLogin()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Login = txbLogin.Text;
            using (var context = Classes.ClassContext.GetContext())
            {
                string loginToFind = txbLogin.Text.ToString();
                var user = context.T_LoginData.FirstOrDefault(c => c.Login == loginToFind);

                if (user != null)
                {
                    var passSalt = user.Pass_Salt;
                    if (Classes.PassHash.FPassHash(Psw.Password, passSalt) == user.Pass_Hash)
                    {
                        if (user.FK_Access_Rights == 5) //admin
                        {
                            MainWindow.Login = user.Login;
                            Classes.AppFrame.frameMain.Navigate(new Pages.Menu.PageAdminMenu());
                        }
                        else if (user.FK_Access_Rights == 6) //manager
                        {
                            Classes.AppFrame.frameMain.Navigate(new Pages.Menu.PageManagerMenu());
                        }
                        else if (user.FK_Access_Rights == 7) //locked
                        {
                            MessageBox.Show("Здравствуйте, " + user.Login + "! Ваш аккаунт был заблокирован системным администратором! Свяжитесь с администрацией или системным администратором.", "Ошибка входа.");
                        }
                        else
                        {
                            MessageBox.Show("Статус аккаунта на распознан!", "Ошибка!");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль.", "Ошибка!");
                    }
                }
                else
                {
                    MessageBox.Show("Пользователь не найден.", "Ошибка!");
                }
            }
        }
    }
}
