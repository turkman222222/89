using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class ManufacturerDialog : Window, INotifyPropertyChanged
    {
        private Manufacturers _originalManufacturer;
        private bool _isEditMode;

        public Manufacturers NewManufacturer { get; private set; }
        public System.Collections.ObjectModel.ObservableCollection<Countries> CountriesList { get; set; }

        private string _manufacturerName;
        public string ManufacturerName
        {
            get => _manufacturerName;
            set { _manufacturerName = value; OnPropertyChanged(); }
        }

        private int? _selectedCountryId;
        public int? SelectedCountryId
        {
            get => _selectedCountryId;
            set { _selectedCountryId = value; OnPropertyChanged(); }
        }

        public string WindowTitle => _isEditMode ? "Редактирование производителя" : "Добавление производителя";

        public event PropertyChangedEventHandler PropertyChanged;

        public ManufacturerDialog(Manufacturers manufacturer = null)
        {
            InitializeComponent();
            DataContext = this;
            LoadCountries();

            if (manufacturer == null)
            {
                _isEditMode = false;
                NewManufacturer = new Manufacturers();
            }
            else
            {
                _isEditMode = true;
                _originalManufacturer = manufacturer;
                ManufacturerName = manufacturer.ManufacturerName;
                SelectedCountryId = manufacturer.CountryID;
            }
        }

        private void LoadCountries()
        {
            try
            {
                CountriesList = new System.Collections.ObjectModel.ObservableCollection<Countries>(
                    AppConnect.baseModel.Countries.OrderBy(c => c.CountryName).ToList());
                cbCountry.ItemsSource = CountriesList;
                cbCountry.DisplayMemberPath = "CountryName";
                cbCountry.SelectedValuePath = "CountryID";

                if (!_isEditMode && CountriesList.Any())
                    cbCountry.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки стран: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(ManufacturerName))
            {
                ShowError("Введите название производителя");
                txtManufacturerName.Focus();
                return false;
            }

            if (ManufacturerName.Length > 100)
            {
                ShowError("Название производителя не должно превышать 100 символов");
                txtManufacturerName.Focus();
                return false;
            }

            if (!SelectedCountryId.HasValue)
            {
                ShowError("Выберите страну");
                cbCountry.Focus();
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
                    NewManufacturer = new Manufacturers
                    {
                        ManufacturerName = ManufacturerName,
                        CountryID = SelectedCountryId
                    };
                }
                else
                {
                    NewManufacturer = new Manufacturers
                    {
                        ManufacturerID = _originalManufacturer.ManufacturerID,
                        ManufacturerName = ManufacturerName,
                        CountryID = SelectedCountryId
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