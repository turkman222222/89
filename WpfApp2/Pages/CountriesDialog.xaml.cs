using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class CountriesDialog : Window, INotifyPropertyChanged
    {
        private Countries _originalCountry;
        private bool _isEditMode;

        public Countries NewCountry { get; private set; }

        private string _countryName;
        public string CountryName
        {
            get => _countryName;
            set { _countryName = value; OnPropertyChanged(); }
        }

        private string _countryCode;
        public string CountryCode
        {
            get => _countryCode;
            set { _countryCode = value; OnPropertyChanged(); }
        }

        public string WindowTitle => _isEditMode ? "Редактирование страны" : "Добавление страны";

        public event PropertyChangedEventHandler PropertyChanged;

        public CountriesDialog(Countries country = null)
        {
            InitializeComponent();
            DataContext = this;

            if (country == null)
            {
                _isEditMode = false;
                NewCountry = new Countries();
            }
            else
            {
                _isEditMode = true;
                _originalCountry = country;
                CountryName = country.CountryName;
                CountryCode = country.CountryCode;
            }
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(CountryName))
            {
                ShowError("Введите название страны");
                txtCountryName.Focus();
                return false;
            }

            if (CountryName.Length > 100)
            {
                ShowError("Название страны не должно превышать 100 символов");
                txtCountryName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(CountryCode) && CountryCode.Length > 3)
            {
                ShowError("Код страны не должен превышать 3 символа");
                txtCountryCode.Focus();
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
                    NewCountry = new Countries
                    {
                        CountryName = CountryName,
                        CountryCode = CountryCode
                    };
                }
                else
                {
                    NewCountry = new Countries
                    {
                        CountryID = _originalCountry.CountryID,
                        CountryName = CountryName,
                        CountryCode = CountryCode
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