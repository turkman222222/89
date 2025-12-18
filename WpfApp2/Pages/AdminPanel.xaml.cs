using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;
using WpfApp2.Dialogs;

namespace WpfApp2.Pages
{
    public partial class AdminPanel : Page
    {
        public AdminPanel()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем все данные
                dgProducts.ItemsSource = AppConnect.baseModel.Products.ToList();
                dgUsers.ItemsSource = AppConnect.baseModel.Users.ToList();
                dgOrders.ItemsSource = AppConnect.baseModel.Orders.ToList();
                dgCategories.ItemsSource = AppConnect.baseModel.Categories.ToList();
                dgManufacturers.ItemsSource = AppConnect.baseModel.Manufacturers.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ТОВАРЫ
        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            EditProductPage addPage = new EditProductPage();
            NavigationService.Navigate(addPage);
        }

        private void btnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products selectedProduct)
            {
                EditProductPage editPage = new EditProductPage(selectedProduct);
                NavigationService.Navigate(editPage);
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Products selectedProduct)
            {
                var result = MessageBox.Show($"Удалить товар '{selectedProduct.ProductName}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        AppConnect.baseModel.Products.Remove(selectedProduct);
                        AppConnect.baseModel.SaveChanges();
                        LoadData();
                        MessageBox.Show("Товар удален", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // ПОЛЬЗОВАТЕЛИ
        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Для регистрации нового пользователя перейдите на страницу регистрации",
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnChangeRole_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is Users selectedUser)
            {
                var dialog = new RoleChangeDialog(selectedUser);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        var userInDb = AppConnect.baseModel.Users
                            .FirstOrDefault(u => u.UserID == selectedUser.UserID);

                        if (userInDb != null)
                        {
                            userInDb.RoleID = dialog.SelectedRole.RoleID;
                            AppConnect.baseModel.SaveChanges();
                            LoadData();
                            MessageBox.Show("Роль пользователя изменена", "Успех",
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
        }

        // КАТЕГОРИИ
        private void btnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CategoryDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    AppConnect.baseModel.Categories.Add(dialog.NewCategory);
                    AppConnect.baseModel.SaveChanges();
                    LoadData();
                    MessageBox.Show("Категория добавлена", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnEditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem is Categories selectedCategory)
            {
                var dialog = new CategoryDialog(selectedCategory);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        var categoryInDb = AppConnect.baseModel.Categories
                            .FirstOrDefault(c => c.CategoryID == selectedCategory.CategoryID);

                        if (categoryInDb != null)
                        {
                            categoryInDb.CategoryName = dialog.NewCategory.CategoryName;
                            categoryInDb.Description = dialog.NewCategory.Description;
                            AppConnect.baseModel.SaveChanges();
                            LoadData();
                            MessageBox.Show("Категория обновлена", "Успех",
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
        }

        private void btnDeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (dgCategories.SelectedItem is Categories selectedCategory)
            {
                var result = MessageBox.Show($"Удалить категорию '{selectedCategory.CategoryName}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        AppConnect.baseModel.Categories.Remove(selectedCategory);
                        AppConnect.baseModel.SaveChanges();
                        LoadData();
                        MessageBox.Show("Категория удалена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // ПРОИЗВОДИТЕЛИ
        private void btnAddManufacturer_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ManufacturerDialog();
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    AppConnect.baseModel.Manufacturers.Add(dialog.NewManufacturer);
                    AppConnect.baseModel.SaveChanges();
                    LoadData();
                    MessageBox.Show("Производитель добавлен", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnEditManufacturer_Click(object sender, RoutedEventArgs e)
        {
            if (dgManufacturers.SelectedItem is Manufacturers selectedManufacturer)
            {
                var dialog = new ManufacturerDialog(selectedManufacturer);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        var manufacturerInDb = AppConnect.baseModel.Manufacturers
                            .FirstOrDefault(m => m.ManufacturerID == selectedManufacturer.ManufacturerID);

                        if (manufacturerInDb != null)
                        {
                            manufacturerInDb.ManufacturerName = dialog.NewManufacturer.ManufacturerName;
                            manufacturerInDb.CountryID = dialog.NewManufacturer.CountryID;
                            AppConnect.baseModel.SaveChanges();
                            LoadData();
                            MessageBox.Show("Производитель обновлен", "Успех",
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
        }

        private void btnDeleteManufacturer_Click(object sender, RoutedEventArgs e)
        {
            if (dgManufacturers.SelectedItem is Manufacturers selectedManufacturer)
            {
                var result = MessageBox.Show($"Удалить производителя '{selectedManufacturer.ManufacturerName}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        AppConnect.baseModel.Manufacturers.Remove(selectedManufacturer);
                        AppConnect.baseModel.SaveChanges();
                        LoadData();
                        MessageBox.Show("Производитель удален", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // НАВИГАЦИЯ
        private void btnCabinet_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserCabinet());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            AppData.CurrentUser = null;
            NavigationService.Navigate(new Mainpage());
        }
    }
}