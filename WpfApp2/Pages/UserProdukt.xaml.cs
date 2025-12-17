using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class UserProdukt : Page
    {
        private ObservableCollection<Products> allProducts;
        private List<Products> originalProducts;
        private List<CartItem> cartItems = new List<CartItem>();

        public UserProdukt()
        {
            InitializeComponent();
            allProducts = new ObservableCollection<Products>();
            LoadProducts();
            LoadCategories();
            LoadManufacturers();
            LoadColors(); // ДОБАВЛЕНО: загрузка цветов
            UpdateUserInfo();
            UpdateStatus("Режим пользователя: просмотр и покупка товаров");
        }

        private void UpdateUserInfo()
        {
            if (AppData.CurrentUser != null)
            {
                tbWelcome.Text = $"Добро пожаловать, {AppData.CurrentUser.FirstName} {AppData.CurrentUser.LastName}!";
                tbUserRole.Text = "Пользователь";
            }
        }

        private void LoadProducts()
        {
            try
            {
                originalProducts = AppConnect.baseModel.Products.ToList();

                // Вручную загружаем связанные данные
                var categories = AppConnect.baseModel.Categories.ToList();
                var manufacturers = AppConnect.baseModel.Manufacturers.ToList();
                var colors = AppConnect.baseModel.Colors.ToList(); // ДОБАВЛЕНО
                var countries = AppConnect.baseModel.Countries.ToList(); // ДОБАВЛЕНО

                foreach (var product in originalProducts)
                {
                    if (product.CategoryID.HasValue)
                    {
                        product.Categories = categories.FirstOrDefault(c => c.CategoryID == product.CategoryID.Value);
                    }
                    if (product.ManufacturerID.HasValue)
                    {
                        product.Manufacturers = manufacturers.FirstOrDefault(m => m.ManufacturerID == product.ManufacturerID.Value);
                        // ДОБАВЛЕНО: загружаем страну производителя
                        if (product.Manufacturers != null && product.Manufacturers.CountryID.HasValue)
                        {
                            product.Manufacturers.Countries = countries.FirstOrDefault(c => c.CountryID == product.Manufacturers.CountryID.Value);
                        }
                    }
                    // ДОБАВЛЕНО: загружаем цвет
                    if (product.ColorID.HasValue)
                    {
                        product.Colors = colors.FirstOrDefault(c => c.ColorID == product.ColorID.Value);
                    }
                }

                // Обновляем коллекцию
                allProducts.Clear();
                foreach (var product in originalProducts)
                {
                    allProducts.Add(product);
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

                var categories = AppConnect.baseModel.Categories.OrderBy(c => c.CategoryName).ToList();
                foreach (var category in categories)
                {
                    catecoriacombo.Items.Add(category.CategoryName);
                }

                catecoriacombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadManufacturers()
        {
            try
            {
                manufacturerCombo.Items.Clear();
                manufacturerCombo.Items.Add("Все производители");

                var manufacturers = AppConnect.baseModel.Manufacturers.OrderBy(m => m.ManufacturerName).ToList();
                foreach (var manufacturer in manufacturers)
                {
                    manufacturerCombo.Items.Add(manufacturer.ManufacturerName);
                }

                manufacturerCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadColors() // НОВЫЙ МЕТОД
        {
            try
            {
                // Если вам нужен комбобокс для фильтрации по цветам, добавьте его в XAML
                // и раскомментируйте этот код:
                /*
                var colors = AppConnect.baseModel.Colors.OrderBy(c => c.ColorName).ToList();
                foreach (var color in colors)
                {
                    // Добавьте в ваш XAML ComboBox с именем cbColor
                    // cbColor.Items.Add(color.ColorName);
                }
                */
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки цветов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (originalProducts == null) return;

                var filtered = originalProducts.AsEnumerable();

                // Поиск по названию и описанию
                if (!string.IsNullOrWhiteSpace(textsearch.Text) && textsearch.Text != "Поиск товаров...")
                {
                    string search = textsearch.Text.ToLower();
                    filtered = filtered.Where(p =>
                        (p.ProductName != null && p.ProductName.ToLower().Contains(search)) ||
                        (p.Description != null && p.Description.ToLower().Contains(search)));
                }

                // Фильтр по категории
                if (catecoriacombo.SelectedIndex > 0)
                {
                    string selectedCategoryName = catecoriacombo.SelectedItem.ToString();
                    filtered = filtered.Where(p => p.Categories != null && p.Categories.CategoryName == selectedCategoryName);
                }

                // Фильтр по производителю
                if (manufacturerCombo.SelectedIndex > 0)
                {
                    string selectedManufacturerName = manufacturerCombo.SelectedItem.ToString();
                    filtered = filtered.Where(p => p.Manufacturers != null && p.Manufacturers.ManufacturerName == selectedManufacturerName);
                }

                // Сортировка
                if (discauntcombo.SelectedIndex > 0)
                {
                    switch (discauntcombo.SelectedIndex)
                    {
                        case 1: // По возрастанию цены
                            filtered = filtered.OrderBy(p => p.Price);
                            break;
                        case 2: // По убыванию цены
                            filtered = filtered.OrderByDescending(p => p.Price);
                            break;
                        case 3: // По названию А-Я
                            filtered = filtered.OrderBy(p => p.ProductName);
                            break;
                        case 4: // По названию Я-А
                            filtered = filtered.OrderByDescending(p => p.ProductName);
                            break;
                    }
                }

                // Обновляем коллекцию
                allProducts.Clear();
                foreach (var product in filtered)
                {
                    allProducts.Add(product);
                }

                tbCount.Text = allProducts.Count.ToString();
                tbStatus.Text = $"Найдено: {allProducts.Count} товаров";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Остальные методы остаются без изменений...
        #region Обработчики событий фильтров

        private void textsearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void discauntcombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void catecoriacombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void manufacturerCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void btnClearFilters_Click(object sender, RoutedEventArgs e)
        {
            textsearch.Text = "";
            catecoriacombo.SelectedIndex = 0;
            discauntcombo.SelectedIndex = 0;
            manufacturerCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        #endregion

        #region Обработчики кнопок пользователя

        private void btnCart_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу корзины
            NavigationService.Navigate(new CartPage(cartItems));
        }

        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Products product)
            {
                // Проверяем, есть ли уже этот товар в корзине
                var existingItem = cartItems.FirstOrDefault(item => item.Product.ProductID == product.ProductID);

                if (existingItem != null)
                {
                    // Если товар уже есть, увеличиваем количество
                    if (existingItem.Quantity < product.StockQuantity)
                    {
                        existingItem.Quantity++;
                        MessageBox.Show($"Количество товара '{product.ProductName}' увеличено до {existingItem.Quantity}",
                            "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Нельзя добавить больше {product.StockQuantity} единиц товара",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    // Если товара нет, добавляем новый
                    cartItems.Add(new CartItem
                    {
                        Product = product,
                        Quantity = 1
                    });
                    MessageBox.Show($"Товар '{product.ProductName}' добавлен в корзину!",
                        "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                UpdateStatus($"Добавлен в корзину: {product.ProductName}");
            }
        }

        private void listprodukts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listprodukts.SelectedItem is Products product)
            {
                string categoryName = product.Categories?.CategoryName ?? "Не указана";
                string manufacturerName = product.Manufacturers?.ManufacturerName ?? "Не указан";
                string colorName = product.Colors?.ColorName ?? product.Color ?? "Не указан"; // Исправлено
                string countryName = product.Manufacturers?.Countries?.CountryName ?? "Не указана";

                MessageBox.Show(
                    $"{product.ProductName}\n\n" +
                    $"Цена: {product.Price:F2}₽\n" +
                    $"Категория: {categoryName}\n" +
                    $"Производитель: {manufacturerName}\n" +
                    $"Страна: {countryName}\n" + // ДОБАВЛЕНО
                    $"Цвет: {colorName}\n" +
                    $"Размер: {product.Size}\n" +
                    $"В наличии: {product.StockQuantity} шт.\n\n" +
                    $"Описание: {product.Description}",
                    "Информация о товаре",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал заказов в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnProfile_Click(object sender, RoutedEventArgs e)
        {
            if (AppData.CurrentUser != null)
            {
                string userInfo =
                    $"👤 Профиль пользователя\n\n" +
                    $"Имя: {AppData.CurrentUser.FirstName}\n" +
                    $"Фамилия: {AppData.CurrentUser.LastName}\n" +
                    $"Логин: {AppData.CurrentUser.Username}\n" +
                    $"Email: {AppData.CurrentUser.Email ?? "Не указан"}\n" +
                    $"Телефон: {AppData.CurrentUser.Phone ?? "Не указан"}\n" +
                    $"Роль: Пользователь";

                MessageBox.Show(userInfo, "Профиль пользователя",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Очищаем корзину при выходе
                cartItems.Clear();
                AppData.CurrentUser = null;
                NavigationService.Navigate(new Mainpage());
            }
        }

        #endregion

        #region Обработчики для текстового поля поиска

        private void textsearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (textsearch.Text == "Поиск товаров...")
            {
                textsearch.Text = "";
                textsearch.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void textsearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textsearch.Text))
            {
                textsearch.Text = "Поиск товаров...";
                textsearch.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        #endregion

        private void UpdateStatus(string message)
        {
            tbStatus.Text = message;
        }
    }
}