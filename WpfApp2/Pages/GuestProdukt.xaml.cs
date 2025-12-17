using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class GuestProdukt : Page
    {
        private List<Products> allProducts;

        public GuestProdukt()
        {
            InitializeComponent();
            LoadProducts();
            LoadCategories();
            UpdateStatus("Гостевой режим: просмотр каталога");
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = AppConnect.baseModel.Products.ToList();

                // Вручную загружаем связанные данные
                var categories = AppConnect.baseModel.Categories.ToList();
                var manufacturers = AppConnect.baseModel.Manufacturers.ToList();
                var suppliers = AppConnect.baseModel.Suppliers.ToList();

                foreach (var product in allProducts)
                {
                    if (product.CategoryID.HasValue)
                    {
                        product.Categories = categories.FirstOrDefault(c => c.CategoryID == product.CategoryID.Value);
                    }
                    if (product.ManufacturerID.HasValue)
                    {
                        product.Manufacturers = manufacturers.FirstOrDefault(m => m.ManufacturerID == product.ManufacturerID.Value);
                    }
                }

                listprodukts.ItemsSource = allProducts;
                tbCount.Text = allProducts.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                catecoriacombo.Items.Clear();
                catecoriacombo.Items.Add("Все категории");

                var categories = AppConnect.baseModel.Categories.ToList();
                foreach (var category in categories)
                {
                    catecoriacombo.Items.Add(category);
                }

                catecoriacombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (allProducts == null) return;

                var filtered = allProducts.AsEnumerable();

                // Поиск
                if (!string.IsNullOrWhiteSpace(textsearch.Text) && textsearch.Text != "Поиск товаров...")
                {
                    string search = textsearch.Text.ToLower();
                    filtered = filtered.Where(p =>
                        p.ProductName.ToLower().Contains(search) ||
                        p.Description.ToLower().Contains(search));
                }

                // Фильтр по категории
                if (catecoriacombo.SelectedIndex > 0 && catecoriacombo.SelectedItem is Categories selectedCategory)
                {
                    filtered = filtered.Where(p => p.CategoryID == selectedCategory.CategoryID);
                }

                // Сортировка
                if (discauntcombo.SelectedIndex > 0)
                {
                    switch (discauntcombo.SelectedIndex)
                    {
                        case 1: filtered = filtered.OrderBy(p => p.Price); break;
                        case 2: filtered = filtered.OrderByDescending(p => p.Price); break;
                        case 3: filtered = filtered.OrderBy(p => p.ProductName); break;
                        case 4: filtered = filtered.OrderByDescending(p => p.ProductName); break;
                    }
                }

                listprodukts.ItemsSource = filtered.ToList();
                tbCount.Text = filtered.Count().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatus(string message)
        {
            tbStatus.Text = message;
        }

        // Обработчики событий
        private void textsearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void discauntcombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void catecoriacombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new reg());
        }

        private void btnLoginRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Mainpage());
        }

        private void listprodukts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listprodukts.SelectedItem is Products product)
            {
                MessageBox.Show($"{product.ProductName}\nЦена: {product.Price:F2}₽\nОписание: {product.Description}",
                    "Информация о товаре", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}