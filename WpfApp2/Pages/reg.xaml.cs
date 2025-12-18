using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class reg : Page
    {
        public reg()
        {
            InitializeComponent();
            Loaded += RegPage_Loaded;

            // Назначаем обработчики событий для валидации
            Username_txt.LostFocus += ValidateUsername;
            Email_txt.LostFocus += ValidateEmail;
            FirstName_txt.LostFocus += ValidateFirstName;
            LastName_txt.LostFocus += ValidateLastName;
            Password_box.LostFocus += ValidatePassword;
            ConfirmPassword_box.LostFocus += ValidateConfirmPassword;
            phone_txt.LostFocus += ValidatePhone;

            // Обработка нажатия Enter
            Username_txt.KeyDown += TextBox_KeyDown;
            Email_txt.KeyDown += TextBox_KeyDown;
            FirstName_txt.KeyDown += TextBox_KeyDown;
            LastName_txt.KeyDown += TextBox_KeyDown;
            phone_txt.KeyDown += TextBox_KeyDown;
            Password_box.KeyDown += PasswordBox_KeyDown;
            ConfirmPassword_box.KeyDown += PasswordBox_KeyDown;
        }

        private void RegPage_Loaded(object sender, RoutedEventArgs e)
        {
            Username_txt.Focus();
        }

        // Методы валидации каждого поля
        private void ValidateUsername(object sender, RoutedEventArgs e)
        {
            string username = Username_txt.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                ShowError(UsernameError, "Логин обязателен");
                Username_txt.BorderBrush = Brushes.Red;
            }
            else if (username.Length < 3)
            {
                ShowError(UsernameError, "Логин должен содержать минимум 3 символа");
                Username_txt.BorderBrush = Brushes.Red;
            }
            else if (AppConnect.baseModel.Users.Any(u => u.Username == username))
            {
                ShowError(UsernameError, "Этот логин уже занят");
                Username_txt.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(UsernameError);
                Username_txt.BorderBrush = Brushes.Gray;
            }
        }

        private void ValidateEmail(object sender, RoutedEventArgs e)
        {
            string email = Email_txt.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                ShowError(EmailError, "Email обязателен");
                Email_txt.BorderBrush = Brushes.Red;
            }
            else if (!IsValidEmail(email))
            {
                ShowError(EmailError, "Введите корректный email адрес");
                Email_txt.BorderBrush = Brushes.Red;
            }
            else if (AppConnect.baseModel.Users.Any(u => u.Email == email))
            {
                ShowError(EmailError, "Этот email уже зарегистрирован");
                Email_txt.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(EmailError);
                Email_txt.BorderBrush = Brushes.Gray;
            }
        }

        private void ValidateFirstName(object sender, RoutedEventArgs e)
        {
            string firstName = FirstName_txt.Text.Trim();

            if (string.IsNullOrEmpty(firstName))
            {
                ShowError(FirstNameError, "Имя обязательно");
                FirstName_txt.BorderBrush = Brushes.Red;
            }
            else if (firstName.Length < 2)
            {
                ShowError(FirstNameError, "Имя должно содержать минимум 2 символа");
                FirstName_txt.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(FirstNameError);
                FirstName_txt.BorderBrush = Brushes.Gray;
            }
        }

        private void ValidateLastName(object sender, RoutedEventArgs e)
        {
            string lastName = LastName_txt.Text.Trim();

            if (string.IsNullOrEmpty(lastName))
            {
                ShowError(LastNameError, "Фамилия обязательна");
                LastName_txt.BorderBrush = Brushes.Red;
            }
            else if (lastName.Length < 2)
            {
                ShowError(LastNameError, "Фамилия должна содержать минимум 2 символа");
                LastName_txt.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(LastNameError);
                LastName_txt.BorderBrush = Brushes.Gray;
            }
        }

        private void ValidatePhone(object sender, RoutedEventArgs e)
        {
            string phone = phone_txt.Text.Trim();

            if (!string.IsNullOrEmpty(phone) && !IsValidPhone(phone))
            {
                ShowError(PhoneError, "Введите корректный номер телефона");
                phone_txt.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(PhoneError);
                phone_txt.BorderBrush = Brushes.Gray;
            }
        }

        private void ValidatePassword(object sender, RoutedEventArgs e)
        {
            string password = Password_box.Password;

            if (string.IsNullOrEmpty(password))
            {
                ShowError(PasswordError, "Пароль обязателен");
                Password_box.BorderBrush = Brushes.Red;
            }
            else if (password.Length < 6)
            {
                ShowError(PasswordError, "Пароль должен содержать минимум 6 символов");
                Password_box.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(PasswordError);
                Password_box.BorderBrush = Brushes.Gray;

                // Проверяем подтверждение пароля, если оно уже введено
                if (!string.IsNullOrEmpty(ConfirmPassword_box.Password))
                {
                    ValidateConfirmPassword(null, null);
                }
            }
        }

        private void ValidateConfirmPassword(object sender, RoutedEventArgs e)
        {
            string password = Password_box.Password;
            string confirmPassword = ConfirmPassword_box.Password;

            if (string.IsNullOrEmpty(confirmPassword))
            {
                ShowError(ConfirmPasswordError, "Подтвердите пароль");
                ConfirmPassword_box.BorderBrush = Brushes.Red;
            }
            else if (password != confirmPassword)
            {
                ShowError(ConfirmPasswordError, "Пароли не совпадают");
                ConfirmPassword_box.BorderBrush = Brushes.Red;
            }
            else
            {
                HideError(ConfirmPasswordError);
                ConfirmPassword_box.BorderBrush = Brushes.Gray;
            }
        }

        // Вспомогательные методы для показа/скрытия ошибок
        private void ShowError(TextBlock errorControl, string message)
        {
            errorControl.Text = message;
            errorControl.Visibility = Visibility.Visible;
        }

        private void HideError(TextBlock errorControl)
        {
            errorControl.Visibility = Visibility.Collapsed;
        }

        // Проверка корректности email
        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        // Проверка корректности телефона
        private bool IsValidPhone(string phone)
        {
            try
            {
                // Разрешаем: +7 (123) 456-78-90, 8(123)4567890, 123-456-7890 и т.д.
                var regex = new Regex(@"^[\+]?[0-9\s\-\(\)]{10,20}$");
                return regex.IsMatch(phone);
            }
            catch
            {
                return false;
            }
        }

        // Проверка всей формы перед отправкой
        private bool ValidateForm()
        {
            // Проверяем все поля по очереди
            ValidateUsername(null, null);
            ValidateEmail(null, null);
            ValidateFirstName(null, null);
            ValidateLastName(null, null);
            ValidatePhone(null, null);
            ValidatePassword(null, null);
            ValidateConfirmPassword(null, null);

            // Проверяем чекбокс согласия
            if (TermsCheckBox.IsChecked != true)
            {
                ShowError(TermsError, "Необходимо принять условия пользовательского соглашения");
                return false;
            }
            else
            {
                HideError(TermsError);
            }

            // Проверяем, есть ли ошибки
            bool hasErrors = UsernameError.Visibility == Visibility.Visible ||
                            EmailError.Visibility == Visibility.Visible ||
                            FirstNameError.Visibility == Visibility.Visible ||
                            LastNameError.Visibility == Visibility.Visible ||
                            PhoneError.Visibility == Visibility.Visible ||
                            PasswordError.Visibility == Visibility.Visible ||
                            ConfirmPasswordError.Visibility == Visibility.Visible;

            return !hasErrors;
        }

        // Обработчик кнопки регистрации
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
            {
                MessageBox.Show("Пожалуйста, исправьте ошибки в форме", "Ошибка валидации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Users newUser = new Users()
                {
                    Username = Username_txt.Text.Trim(),
                    Email = Email_txt.Text.Trim(),
                    FirstName = FirstName_txt.Text.Trim(),
                    LastName = LastName_txt.Text.Trim(),
                    Phone = phone_txt.Text.Trim(),
                    password = Password_box.Password,
                    RoleID = 3, // Роль покупателя
                    RegistrationDate = DateTime.Now,
                    login = Username_txt.Text.Trim(),
                    Address = "" // Можно добавить поле для адреса в будущем
                };

                AppConnect.baseModel.Users.Add(newUser);
                AppConnect.baseModel.SaveChanges();

                MessageBox.Show("Регистрация успешно завершена!\n\nТеперь вы можете войти в систему используя ваш логин и пароль.",
                    "Успешная регистрация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Очищаем форму
                ClearForm();

                // Перенаправляем на страницу входа (предполагается, что она называется LoginPage)
                NavigationService.Navigate(new Mainpage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}\n\nПожалуйста, попробуйте еще раз.",
                    "Ошибка регистрации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Очистка формы
        private void ClearForm()
        {
            Username_txt.Text = "";
            Email_txt.Text = "";
            FirstName_txt.Text = "";
            LastName_txt.Text = "";
            phone_txt.Text = "";
            Password_box.Password = "";
            ConfirmPassword_box.Password = "";
            TermsCheckBox.IsChecked = false;

            // Скрываем все ошибки
            HideError(UsernameError);
            HideError(EmailError);
            HideError(FirstNameError);
            HideError(LastNameError);
            HideError(PhoneError);
            HideError(PasswordError);
            HideError(ConfirmPasswordError);
            HideError(TermsError);

            // Сбрасываем цвет границ
            Username_txt.BorderBrush = Brushes.Gray;
            Email_txt.BorderBrush = Brushes.Gray;
            FirstName_txt.BorderBrush = Brushes.Gray;
            LastName_txt.BorderBrush = Brushes.Gray;
            phone_txt.BorderBrush = Brushes.Gray;
            Password_box.BorderBrush = Brushes.Gray;
            ConfirmPassword_box.BorderBrush = Brushes.Gray;
        }

        // Переход на страницу входа
        private void LoginLink_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new Mainpage()); // Замените LoginPage на вашу страницу входа
        }

        // Обработка нажатия Enter для перехода между полями
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var uiElement = e.OriginalSource as UIElement;
                if (uiElement != null)
                {
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                }
            }
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var uiElement = e.OriginalSource as UIElement;
                if (uiElement != null)
                {
                    e.Handled = true;
                    uiElement.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                }
            }
        }
    }
}