using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class Mainpage : Page
    {
        public Mainpage()
        {
            try
            {
                InitializeComponent();
                Loaded += (s, e) => login.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(password.Password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка на гостя
            if (login.Text.ToLower() == "гость" || login.Text.ToLower() == "guest")
            {
                EnterAsGuest();
                return;
            }

            AuthenticateUser();
        }

        private void AuthenticateUser()
        {
            try
            {
                Users userObj = null;

                // Сначала пробуем найти по логину
                userObj = AppConnect.baseModel.Users.FirstOrDefault(x =>
                    x.Username == login.Text && x.password == password.Password);

                // Если не нашли по логину, пробуем по email
                if (userObj == null && login.Text.Contains("@"))
                {
                    userObj = AppConnect.baseModel.Users.FirstOrDefault(x =>
                        x.Email == login.Text && x.password == password.Password);
                }

                // Если не нашли по email, пробуем по телефону
                if (userObj == null)
                {
                    string cleanPhone = new string(login.Text.Where(char.IsDigit).ToArray());
                    if (!string.IsNullOrEmpty(cleanPhone))
                    {
                        userObj = AppConnect.baseModel.Users.FirstOrDefault(x =>
                            x.Phone != null && x.Phone.Contains(cleanPhone) &&
                            x.password == password.Password);
                    }
                }

                if (userObj == null)
                {
                    MessageBox.Show("Неверные учетные данные", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем пользователя в AppData
                AppData.CurrentUser = userObj;
                NavigateBasedOnRole(userObj);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EnterAsGuest()
        {
            try
            {
                AppData.CurrentUser = null;
                MessageBox.Show("Добро пожаловать в гостевой режим!\nВы можете просматривать каталог товаров.",
                    "Гостевой доступ", MessageBoxButton.OK, MessageBoxImage.Information);

                // ИЗМЕНЕНО: Переход на страницу для гостя - используем GuestProdukt вместо Produkt
                var guestPage = new GuestProdukt();

                // Используем NavigationService для навигации
                if (NavigationService != null)
                {
                    NavigationService.Navigate(guestPage);
                }
                else
                {
                    // Если NavigationService null, создаем новое окно
                    var window = new MainWindow();
                    window.MainFrame.Navigate(guestPage);
                    window.Show();

                    // Закрываем текущее окно, если есть
                    var currentWindow = Window.GetWindow(this);
                    currentWindow?.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа как гость: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavigateBasedOnRole(Users user)
        {
            try
            {
                Page targetPage = null;
                string roleName = "";

                switch (user.RoleID)
                {
                    case 1: // Администратор
                        roleName = "Администратор";
                        targetPage = new AdminPanel();
                        break;
                    case 2: // Менеджер
                        roleName = "Менеджер";
                        targetPage = new ManagerPanel();
                        break;
                    case 3: // Пользователь
                        roleName = "Пользователь";
                        targetPage = new UserProdukt(); // Используем UserProdukt вместо Produkt
                        break;
                    default:
                        MessageBox.Show("Неизвестная роль", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                }

                MessageBox.Show($"Добро пожаловать, {roleName} {user.FirstName}!",
                    "Авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

                if (NavigationService != null)
                {
                    NavigationService.Navigate(targetPage);
                }
                else
                {
                    var window = new MainWindow();
                    window.MainFrame.Navigate(targetPage);
                    window.Show();

                    var currentWindow = Window.GetWindow(this);
                    currentWindow?.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка навигации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void reg_btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                reg regPage = new reg();
                if (NavigationService != null)
                {
                    NavigationService.Navigate(regPage);
                }
                else
                {
                    var window = new MainWindow();
                    window.MainFrame.Navigate(regPage);
                    window.Show();

                    var currentWindow = Window.GetWindow(this);
                    currentWindow?.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода к регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            EnterAsGuest();
        }

        // Обработчики для нажатия Enter в полях ввода
        private void login_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                password.Focus();
            }
        }

        private void password_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                Button_Click(sender, e);
            }
        }
    }
}