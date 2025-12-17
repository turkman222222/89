using System;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp2.Dialogs
{
    public partial class StatusChangeDialog : Window
    {
        public string SelectedStatus { get; private set; }

        public StatusChangeDialog(string currentStatus)
        {
            InitializeComponent();
            InitializeWindow(currentStatus);
        }

        private void InitializeWindow(string currentStatus)
        {
            tbCurrentStatus.Text = currentStatus ?? "Не указан";

            // Выбираем текущий статус в комбобоксе
            foreach (var item in cbStatus.Items)
            {
                if (item is ComboBoxItem comboBoxItem && comboBoxItem.Content.ToString() == currentStatus)
                {
                    cbStatus.SelectedItem = item;
                    break;
                }
            }

            // Если не нашли, выбираем первый элемент
            if (cbStatus.SelectedItem == null && cbStatus.Items.Count > 0)
            {
                cbStatus.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbStatus.SelectedItem is ComboBoxItem selectedItem)
            {
                SelectedStatus = selectedItem.Content.ToString();
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Выберите статус", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}