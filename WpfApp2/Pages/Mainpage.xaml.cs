using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class Mainpage : Page
    {
        public Mainpage()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Проверка на вход как гость
            if (login.Text.ToLower() == "гость" || login.Text.ToLower() == "guest")
            {
                EnterAsGuest();
                return;
            }

            // Обычная авторизация
            AuthenticateUser();
        }

        private void AuthenticateUser()
        {
            try
            {
                // Проверяем, что поля не пустые
                if (string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(password.Password))
                {
                    MessageBox.Show("Введите логин и пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // ПРАВИЛЬНАЯ проверка: логин И пароль
                var userObj = AppConnect.baseModel.Users.FirstOrDefault(x =>
                    x.Username == login.Text &&
                    x.password == password.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    // Сохраняем информацию о текущем пользователе
                    

                    NavigateBasedOnRole(userObj);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EnterAsGuest()
        {
            try
            {
                // Создаем гостевого пользователя
                var guestUser = new Users
                {
                    UserID = 0,
                    Username = "Гость",
                    FirstName = "Гость",
                    RoleID = 4, // Или любое другое число для роли гостя
                    // Остальные поля можно оставить null или пустыми
                };

                // Сохраняем гостя
                

                MessageBox.Show("Добро пожаловать, Гость!", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Переход на страницу для гостя
                Produkt guestPage = new Produkt();
                NavigationService.Navigate(guestPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateBasedOnRole(Users user)
        {
            string roleName = "";
            Page targetPage = null;

            switch (user.RoleID)
            {
                case 1:
                    roleName = "Администратор";
                    targetPage = new Produkt();
                    break;
                case 2:
                    roleName = "Менеджер";
                    targetPage = new Produkt();
                    break;
                case 3:
                    roleName = "Пользователь";
                    targetPage = new Produkt();
                    break;
                case 4:
                    roleName = "Гость";
                    targetPage = new Produkt();
                    break;
                default:
                    MessageBox.Show("Неизвестная роль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
            }

            if (user.RoleID != 4) // Для гостя не показываем это сообщение
            {
                MessageBox.Show($"Здравствуйте, {roleName} {user.FirstName}!",
                    "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            NavigationService.Navigate(targetPage);
        }

        // Альтернативный вариант: отдельная кнопка для входа как гость
        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            EnterAsGuest();
        }

        private void login_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Можно добавить автоматический вход как гостя при определенных условиях
        }

        private void reg_btn_Click(object sender, RoutedEventArgs e)
        {
            reg reg = new reg();
            NavigationService.Navigate(reg);
        }
    }
}