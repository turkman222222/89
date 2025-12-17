using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class ColorsDialog : Window, INotifyPropertyChanged
    {
        private Colors _originalColor;
        private bool _isEditMode;

        public Colors NewColor { get; private set; }

        private string _colorName;
        public string ColorName
        {
            get => _colorName;
            set { _colorName = value; OnPropertyChanged(); }
        }

        private string _hexCode;
        public string HexCode
        {
            get => _hexCode;
            set { _hexCode = value; OnPropertyChanged(); }
        }

        public string WindowTitle => _isEditMode ? "Редактирование цвета" : "Добавление цвета";

        public event PropertyChangedEventHandler PropertyChanged;

        public ColorsDialog(Colors color = null)
        {
            InitializeComponent();
            DataContext = this;

            if (color == null)
            {
                _isEditMode = false;
                NewColor = new Colors();
            }
            else
            {
                _isEditMode = true;
                _originalColor = color;
                ColorName = color.ColorName;
                HexCode = color.HexCode;
            }
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(ColorName))
            {
                ShowError("Введите название цвета");
                txtColorName.Focus();
                return false;
            }

            if (ColorName.Length > 50)
            {
                ShowError("Название цвета не должно превышать 50 символов");
                txtColorName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(HexCode) && !System.Text.RegularExpressions.Regex.IsMatch(HexCode, "^#[0-9A-Fa-f]{6}$"))
            {
                ShowError("HEX-код должен быть в формате #RRGGBB (например, #FF0000)");
                txtHexCode.Focus();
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
                if (!_isEditMode)
                {
                    NewColor = new Colors
                    {
                        ColorName = ColorName,
                        HexCode = HexCode
                    };
                }
                else
                {
                    NewColor = new Colors
                    {
                        ColorID = _originalColor.ColorID,
                        ColorName = ColorName,
                        HexCode = HexCode
                    };
                }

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

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}