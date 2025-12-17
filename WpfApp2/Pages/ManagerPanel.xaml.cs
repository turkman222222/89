using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;
using WpfApp2.Dialogs;

namespace WpfApp2.Pages
{
    public partial class ManagerPanel : Page
    {
        public ManagerPanel()
        {
            InitializeComponent();
            LoadData();
            LoadStatistics();
        }

        private void LoadData()
        {
            try
            {
                dgProducts.ItemsSource = AppConnect.baseModel.Products.ToList();
                dgOrders.ItemsSource = AppConnect.baseModel.Orders.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadStatistics()
        {
            try
            {
                // Общая статистика
                int totalProducts = AppConnect.baseModel.Products.Count();
                int totalOrders = AppConnect.baseModel.Orders.Count();
                decimal totalRevenue = AppConnect.baseModel.Orders.Sum(o => o.TotalAmount ?? 0);
                decimal averageOrder = totalOrders > 0 ? totalRevenue / totalOrders : 0;

                tbTotalProducts.Text = totalProducts.ToString();
                tbTotalOrders.Text = totalOrders.ToString();
                tbTotalRevenue.Text = $"{totalRevenue:F2}₽";
                tbAverageOrder.Text = $"{averageOrder:F2}₽";

                // Популярные товары
                var popularProducts = AppConnect.baseModel.OrderItems
                    .GroupBy(oi => oi.ProductID)
                    .Select(g => new
                    {
                        ProductID = g.Key,
                        ProductName = AppConnect.baseModel.Products
                            .First(p => p.ProductID == g.Key).ProductName,
                        SoldCount = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(x => x.SoldCount)
                    .Take(5)
                    .ToList();

                lvPopularProducts.ItemsSource = popularProducts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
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

        // ЗАКАЗЫ
        private void cbOrderStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterOrders();
        }

        private void FilterOrders()
        {
            try
            {
                var allOrders = AppConnect.baseModel.Orders.ToList();

                if (cbOrderStatus.SelectedIndex > 0)
                {
                    string status = "";
                    switch (cbOrderStatus.SelectedIndex)
                    {
                        case 1: status = "Новый"; break;
                        case 2: status = "В обработке"; break;
                        case 3: status = "Выполнен"; break;
                        case 4: status = "Отменен"; break;
                    }

                    dgOrders.ItemsSource = allOrders
                        .Where(o => o.Status == status)
                        .ToList();
                }
                else
                {
                    dgOrders.ItemsSource = allOrders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnChangeOrderStatus_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders selectedOrder)
            {
                var dialog = new StatusChangeDialog(selectedOrder.Status);
                if (dialog.ShowDialog() == true)
                {
                    try
                    {
                        var orderInDb = AppConnect.baseModel.Orders
                            .FirstOrDefault(o => o.OrderID == selectedOrder.OrderID);

                        if (orderInDb != null)
                        {
                            orderInDb.Status = dialog.SelectedStatus;
                            AppConnect.baseModel.SaveChanges();
                            LoadData();
                            MessageBox.Show("Статус заказа изменен", "Успех",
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

        // НАВИГАЦИЯ
        private void btnCabinet_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserCabinet());
        }

        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Produkt());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            AppData.CurrentUser = null;
            NavigationService.Navigate(new Mainpage());
        }
    }
}