using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Pages
{
    public partial class CartPage : Page
    {
        private List<CartItem> cartItems;

        public CartPage(List<CartItem> items)
        {
            InitializeComponent();
            cartItems = items ?? new List<CartItem>();
            LoadCart();
            UpdateSummary();

            // Автозаполнение адреса из профиля пользователя
            if (AppData.CurrentUser != null && !string.IsNullOrEmpty(AppData.CurrentUser.Address))
            {
                txtShippingAddress.Text = AppData.CurrentUser.Address;
            }
        }

        private void LoadCart()
        {
            if (cartItems.Count == 0)
            {
                emptyCartGrid.Visibility = Visibility.Visible;
                lvCartItems.Visibility = Visibility.Collapsed;
                return;
            }

            emptyCartGrid.Visibility = Visibility.Collapsed;
            lvCartItems.Visibility = Visibility.Visible;
            lvCartItems.ItemsSource = null;
            lvCartItems.ItemsSource = cartItems;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            int totalItems = cartItems.Sum(item => item.Quantity);
            decimal subtotal = cartItems.Sum(item => item.TotalPrice);
            decimal total = subtotal; // Доставка бесплатная

            tbItemsCount.Text = totalItems.ToString();
            tbSubtotal.Text = $"{subtotal:F2}₽";
            tbTotalPrice.Text = $"{total:F2}₽";

            tbCartSummary.Text = $"{totalItems} товар(ов) на сумму {total:F2}₽";
            tbStatus.Text = $"В корзине: {totalItems} позиций";
        }

        private void DecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && int.TryParse(button.Tag?.ToString(), out int productId))
            {
                var item = cartItems.FirstOrDefault(i => i.Product.ProductID == productId);
                if (item != null && item.Quantity > 1)
                {
                    item.Quantity--;
                    UpdateSummary();
                }
            }
        }

        private void IncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && int.TryParse(button.Tag?.ToString(), out int productId))
            {
                var item = cartItems.FirstOrDefault(i => i.Product.ProductID == productId);
                if (item != null)
                {
                    // Проверяем наличие на складе
                    if (item.Quantity < item.Product.StockQuantity)
                    {
                        item.Quantity++;
                        UpdateSummary();
                    }
                    else
                    {
                        MessageBox.Show($"Нельзя добавить больше {item.Product.StockQuantity} единиц товара",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void Quantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox && textBox.DataContext is CartItem item)
            {
                if (int.TryParse(textBox.Text, out int quantity) && quantity > 0)
                {
                    if (quantity <= item.Product.StockQuantity)
                    {
                        item.Quantity = quantity;
                        UpdateSummary();
                    }
                    else
                    {
                        MessageBox.Show($"Нельзя добавить больше {item.Product.StockQuantity} единиц товара",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        textBox.Text = item.Quantity.ToString();
                    }
                }
                else
                {
                    textBox.Text = item.Quantity.ToString();
                }
            }
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && int.TryParse(button.Tag?.ToString(), out int productId))
            {
                var item = cartItems.FirstOrDefault(i => i.Product.ProductID == productId);
                if (item != null)
                {
                    var result = MessageBox.Show($"Удалить '{item.Product.ProductName}' из корзины?",
                        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        cartItems.Remove(item);
                        LoadCart();
                        MessageBox.Show("Товар удален из корзины", "Корзина",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShippingAddress.Text))
            {
                MessageBox.Show("Укажите адрес доставки", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtShippingAddress.Focus();
                return;
            }

            try
            {
                // Создаем заказ
                var order = new Orders
                {
                    UserID = AppData.CurrentUser?.UserID ?? 0,
                    OrderDate = DateTime.Now,
                    Status = "Новый",
                    TotalAmount = cartItems.Sum(item => item.TotalPrice),
                    ShippingAddress = txtShippingAddress.Text,
                    
                };

                AppConnect.baseModel.Orders.Add(order);
                AppConnect.baseModel.SaveChanges();

                // Добавляем товары в заказ
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItems
                    {
                        OrderID = order.OrderID,
                        ProductID = cartItem.Product.ProductID,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.Product.Price,
                        
                    };
                    AppConnect.baseModel.OrderItems.Add(orderItem);

                    // Уменьшаем количество на складе
                    var product = AppConnect.baseModel.Products
                        .FirstOrDefault(p => p.ProductID == cartItem.Product.ProductID);
                    if (product != null && product.StockQuantity.HasValue)
                    {
                        product.StockQuantity -= cartItem.Quantity;
                    }
                }

                AppConnect.baseModel.SaveChanges();

                MessageBox.Show($"Заказ №{order.OrderID} успешно оформлен!\n\n" +
                    $"Статус: {order.Status}\n" +
                    $"Сумма: {order.TotalAmount:F2}₽\n" +
                    $"Адрес доставки: {order.ShippingAddress}\n\n" +
                    "Вы можете отслеживать статус заказа в разделе 'Мои заказы'",
                    "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);

                // Очищаем корзину
                cartItems.Clear();
                LoadCart();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnContinueShopping_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void btnClearCart_Click(object sender, RoutedEventArgs e)
        {
            if (!cartItems.Any()) return;

            var result = MessageBox.Show("Очистить корзину полностью?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                cartItems.Clear();
                LoadCart();
                UpdateSummary();
                MessageBox.Show("Корзина очищена", "Корзина",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnGoToCatalog_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserProdukt());
        }
    }
}