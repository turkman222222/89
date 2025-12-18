using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class EditProductPage : Page
    {
        private Products _currentProduct;
        private bool _isEditMode;
        private Products _originalProduct;
        private string _pageTitle;

        public EditProductPage(Products product = null)
        {
            InitializeComponent();

            if (product == null)
            {
                _isEditMode = false;
                _pageTitle = "Добавление нового товара";
                _currentProduct = new Products
                {
                    Price = 0,
                    StockQuantity = 0
                };
            }
            else
            {
                _isEditMode = true;
                _originalProduct = product;
                _currentProduct = new Products
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    CategoryID = product.CategoryID,
                    ManufacturerID = product.ManufacturerID,
                    SupplierID = product.SupplierID,
                    Price = product.Price,
                    OldPrice = product.OldPrice,
                    ColorID = product.ColorID,
                    Size = product.Size,
                    StockQuantity = product.StockQuantity,
                    ImagePath = product.ImagePath
                };
                _pageTitle = $"Редактирование товара: {product.ProductName}";
            }

            DataContext = _currentProduct;
            LoadComboBoxData();

            // Устанавливаем заголовок в TextBlock
            tbTitle.Text = _pageTitle;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Загружаем категории
                var categories = AppConnect.baseModel.Categories.ToList();
                cbCategory.ItemsSource = categories;

                // Загружаем производителей
                var manufacturers = AppConnect.baseModel.Manufacturers.ToList();
                cbManufacturer.ItemsSource = manufacturers;

                // Загружаем поставщиков
                var suppliers = AppConnect.baseModel.Suppliers.ToList();
                cbSupplier.ItemsSource = suppliers;

                // Если режим добавления, устанавливаем первый элемент
                if (!_isEditMode)
                {
                    if (categories.Any())
                        cbCategory.SelectedIndex = 0;
                    if (manufacturers.Any())
                        cbManufacturer.SelectedIndex = 0;
                    if (suppliers.Any())
                        cbSupplier.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateData()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(_currentProduct.ProductName))
            {
                ShowError("Введите название товара");
                txtProductName.Focus();
                return false;
            }

            if (!_currentProduct.CategoryID.HasValue || _currentProduct.CategoryID <= 0)
            {
                ShowError("Выберите категорию");
                cbCategory.Focus();
                return false;
            }

            if (!_currentProduct.ManufacturerID.HasValue || _currentProduct.ManufacturerID <= 0)
            {
                ShowError("Выберите производителя");
                cbManufacturer.Focus();
                return false;
            }

            if (_currentProduct.Price <= 0)
            {
                ShowError("Цена должна быть больше 0");
                txtPrice.Focus();
                return false;
            }

            if (!_currentProduct.StockQuantity.HasValue || _currentProduct.StockQuantity < 0)
            {
                ShowError("Введите корректное количество на складе");
                txtStockQuantity.Focus();
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            errorBorder.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            errorBorder.Visibility = Visibility.Collapsed;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                if (!_isEditMode)
                {
                    // Добавление нового товара
                    AppConnect.baseModel.Products.Add(_currentProduct);
                }
                else
                {
                    // Находим товар в базе данных для редактирования
                    var productInDb = AppConnect.baseModel.Products
                        .FirstOrDefault(p => p.ProductID == _originalProduct.ProductID);

                    if (productInDb != null)
                    {
                        // Обновляем свойства
                        productInDb.ProductName = _currentProduct.ProductName;
                        productInDb.Description = _currentProduct.Description;
                        productInDb.CategoryID = _currentProduct.CategoryID;
                        productInDb.ManufacturerID = _currentProduct.ManufacturerID;
                        productInDb.SupplierID = _currentProduct.SupplierID;
                        productInDb.Price = _currentProduct.Price;
                        productInDb.OldPrice = _currentProduct.OldPrice;
                        productInDb.ColorID = _currentProduct.ColorID;
                        productInDb.Size = _currentProduct.Size;
                        productInDb.StockQuantity = _currentProduct.StockQuantity;
                        productInDb.ImagePath = _currentProduct.ImagePath;
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден в базе данных", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }

                AppConnect.baseModel.SaveChanges();

                MessageBox.Show(_isEditMode ? "Товар успешно обновлен" : "Товар успешно добавлен",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Возвращаемся на предыдущую страницу
                if (NavigationService.CanGoBack)
                    NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Возвращаемся на предыдущую страницу
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }

        // Обработчик нажатия Escape
        protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                btnCancel_Click(null, null);
                e.Handled = true;
            }
            base.OnPreviewKeyDown(e);
        }
    }
}