using System;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class CategoryDialog : Window
    {
        public Categories NewCategory { get; private set; }
        private Categories _originalCategory;
        private bool _isEditMode;

        public string WindowTitle => _isEditMode ? "Редактирование категории" : "Добавление категории";

        public CategoryDialog(Categories category = null)
        {
            InitializeComponent();

            if (category == null)
            {
                _isEditMode = false;
                NewCategory = new Categories();
            }
            else
            {
                _isEditMode = true;
                _originalCategory = category;
                NewCategory = new Categories
                {
                    CategoryID = category.CategoryID,
                    CategoryName = category.CategoryName,
                    Description = category.Description
                };
            }

            DataContext = this;
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(NewCategory.CategoryName))
            {
                ShowError("Введите название категории");
                txtCategoryName.Focus();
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

            try
            {
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}