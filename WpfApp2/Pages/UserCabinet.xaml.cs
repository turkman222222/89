using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;
using WpfApp2.Dialogs;

namespace WpfApp2.Pages
{
    public partial class UserCabinet : Page
    {
        private Users currentUser;

        public UserCabinet()
        {
            InitializeComponent();
            LoadUserData();
            LoadStatistics();
        }

        private void LoadUserData()
        {
            currentUser = AppData.CurrentUser;
            if (currentUser == null) return;

            DataContext = currentUser;

            // Получаем название роли
            var role = AppConnect.baseModel.Roles.FirstOrDefault(r => r.RoleID == currentUser.RoleID);
            tbRole.Text = role?.RoleName ?? "Неизвестно";
        }

        private void LoadStatistics()
        {
            if (currentUser == null) return;

            try
            {
                // Заказы пользователя
                var orders = AppConnect.baseModel.Orders
                    .Where(o => o.UserID == currentUser.UserID)
                    .ToList();

                int totalOrders = orders.Count;
                decimal totalSpent = orders.Sum(o => o.TotalAmount ?? 0);
                var lastOrder = orders.OrderByDescending(o => o.OrderDate).FirstOrDefault();

                tbTotalOrders.Text = totalOrders.ToString();
                tbTotalSpent.Text = $"{totalSpent:F2}₽";
                tbLastOrder.Text = lastOrder != null ?
                    $"Последний заказ: {lastOrder.OrderDate:dd.MM.yyyy}" :
                    "Заказов пока нет";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var userInDb = AppConnect.baseModel.Users
                    .FirstOrDefault(u => u.UserID == currentUser.UserID);

                if (userInDb != null)
                {
                    // Обновляем только разрешенные поля (кроме роли)
                    userInDb.FirstName = txtFirstName.Text;
                    userInDb.LastName = txtLastName.Text;
                    userInDb.Email = txtEmail.Text;
                    userInDb.Phone = txtPhone.Text;
                    userInDb.Address = txtAddress.Text;

                    AppConnect.baseModel.SaveChanges();
                    AppData.CurrentUser = userInDb; // Обновляем в AppData

                    MessageBox.Show("Данные сохранены", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ChangePasswordDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var userInDb = AppConnect.baseModel.Users
                        .FirstOrDefault(u => u.UserID == currentUser.UserID);

                    if (userInDb != null)
                    {
                        userInDb.password = dialog.NewPassword;
                        AppConnect.baseModel.SaveChanges();

                        MessageBox.Show("Пароль изменен", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnGoToCart_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CartPage(new System.Collections.Generic.List<CartItem>()));
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}