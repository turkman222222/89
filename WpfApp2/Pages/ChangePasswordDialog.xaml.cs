using System;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class ChangePasswordDialog : Window
    {
        public string NewPassword { get; private set; }

        public ChangePasswordDialog()
        {
            InitializeComponent();
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            // Проверка старого пароля (если пользователь авторизован)
            if (AppData.CurrentUser != null)
            {
                string oldPassword = txtOldPassword.Password;
                if (AppData.CurrentUser.password != oldPassword)
                {
                    ShowError("Неверный текущий пароль");
                    txtOldPassword.Focus();
                    return false;
                }
            }

            string newPassword = txtNewPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowError("Введите новый пароль");
                txtNewPassword.Focus();
                return false;
            }

            if (newPassword.Length < 6)
            {
                ShowError("Пароль должен содержать минимум 6 символов");
                txtNewPassword.Focus();
                return false;
            }

            if (newPassword != confirmPassword)
            {
                ShowError("Пароли не совпадают");
                txtConfirmPassword.Focus();
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            errorBorder.Visibility = Visibility.Visible;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate())
                return;

            NewPassword = txtNewPassword.Password;
            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}