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
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    /// <summary>
    /// Логика взаимодействия для Mainpage.xaml
    /// </summary>
    public partial class Mainpage : Page
    {
        public Mainpage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
      
                var userObj = AppConnect.baseModel.users.FirstOrDefault(x =>
                    x.login == login.Text &&
                    x.password == password.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет!", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    switch (userObj.role)
                    {
                        case 1:
                            MessageBox.Show("Здравствуйте, Администратор " + userObj.FIO + "!",
                                "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            Produkt ffsfff = new Produkt();
                            NavigationService.Navigate(ffsfff);
                            break;
                        case 2:
                            MessageBox.Show("Здравствуйте, Менеджер " + userObj.FIO + "!",
                                "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            Produkt ffsf = new Produkt();
                            NavigationService.Navigate(ffsf);
                            break;
                        case 3:
                            MessageBox.Show("Здравствуйте, пользователь " + userObj.FIO + "!",
                                "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                            Produkt ffsff = new Produkt();
                            NavigationService.Navigate(ffsff);
                            break;
                        default:
                            MessageBox.Show("Данные не обнаружены!", "Уведомление",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка " + ex.Message + ". Критическая работа приложения!",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
