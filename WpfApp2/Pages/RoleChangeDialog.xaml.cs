using System;
using System.Linq;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class RoleChangeDialog : Window
    {
        private Users _user;
        public Roles SelectedRole { get; private set; }

        public RoleChangeDialog(Users user)
        {
            InitializeComponent();
            _user = user;
            InitializeWindow();
        }

        private void InitializeWindow()
        {
            try
            {
                // Отображаем информацию о пользователе
                tbUserName.Text = $"{_user.FirstName} {_user.LastName} ({_user.Username})";

                // Получаем текущую роль
                var currentRole = AppConnect.baseModel.Roles
                    .FirstOrDefault(r => r.RoleID == _user.RoleID);
                tbCurrentRole.Text = $"Текущая роль: {currentRole?.RoleName ?? "Неизвестно"}";

                // Загружаем все роли
                var roles = AppConnect.baseModel.Roles.ToList();
                cbRoles.ItemsSource = roles;

                // Выбираем текущую роль
                cbRoles.SelectedValue = _user.RoleID;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbRoles.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedRole = cbRoles.SelectedItem as Roles;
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