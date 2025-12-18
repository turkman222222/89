using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class ManufacturerDialog : Window, INotifyPropertyChanged
    {
        private Manufacturers _originalManufacturer;
        private bool _isEditMode;
        private bool _isSaving = false;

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

        private Countries _selectedCountry;
        public Countries SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                _selectedCountry = value;
                OnPropertyChanged();
                if (value != null)
                {
                    SelectedCountryId = value.CountryID;
                }
                else
                {
                    SelectedCountryId = null;
                }
            }
        }

        public string WindowTitle => _isEditMode ? "Редактирование производителя" : "Добавление производителя";

        public event PropertyChangedEventHandler PropertyChanged;

        public ManufacturerDialog(Manufacturers manufacturer = null)
        {
            InitializeComponent();
            DataContext = this;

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

            Loaded += ManufacturerDialog_Loaded;
        }

        private void ManufacturerDialog_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCountries();
        }

        private void LoadCountries()
        {
            try
            {
                // Загружаем страны из базы данных
                CountriesList = new System.Collections.ObjectModel.ObservableCollection<Countries>(
                    AppConnect.baseModel.Countries.OrderBy(c => c.CountryName).ToList());

                // Привязываем данные к ComboBox
                cbCountry.ItemsSource = CountriesList;
                cbCountry.DisplayMemberPath = "CountryName";
                cbCountry.SelectedValuePath = "CountryID";

                // Если это добавление нового производителя, выбираем первую страну по умолчанию
                if (!_isEditMode && CountriesList.Any())
                {
                    cbCountry.SelectedIndex = 0;
                    SelectedCountry = CountriesList.First();
                }
                // Если это редактирование, устанавливаем выбранную страну
                else if (_isEditMode && _originalManufacturer != null)
                {
                    // Ищем страну по ID
                    if (_originalManufacturer.CountryID.HasValue)
                    {
                        var country = CountriesList.FirstOrDefault(c => c.CountryID == _originalManufacturer.CountryID.Value);
                        if (country != null)
                        {
                            cbCountry.SelectedItem = country;
                            SelectedCountry = country;
                        }
                        else if (CountriesList.Any())
                        {
                            // Если страна не найдена, выбираем первую
                            cbCountry.SelectedIndex = 0;
                            SelectedCountry = CountriesList.First();
                        }
                    }
                    else if (CountriesList.Any())
                    {
                        // Если у производителя нет страны, выбираем первую
                        cbCountry.SelectedIndex = 0;
                        SelectedCountry = CountriesList.First();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки стран: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool Validate()
        {
            // Скрываем сообщение об ошибке
            errorBorder.Visibility = Visibility.Collapsed;

            // Проверка названия производителя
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

            // Проверка выбора страны
            if (!SelectedCountryId.HasValue || SelectedCountry == null)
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
            if (_isSaving) return;
            _isSaving = true;

            try
            {
                if (!Validate())
                {
                    _isSaving = false;
                    return;
                }

                if (!_isEditMode)
                {
                    // Создание нового производителя
                    NewManufacturer = new Manufacturers
                    {
                        ManufacturerName = ManufacturerName.Trim(),
                        CountryID = SelectedCountryId
                    };
                }
                else
                {
                    // ПЕРЕСОЗДАНИЕ объекта с теми же значениями полей, но новый экземпляр
                    NewManufacturer = new Manufacturers
                    {
                        ManufacturerID = _originalManufacturer.ManufacturerID,
                        ManufacturerName = ManufacturerName.Trim(),
                        CountryID = SelectedCountryId
                    };
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _isSaving = false;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Обработчик события выбора страны
        private void cbCountry_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCountry.SelectedItem is Countries selectedCountry)
            {
                SelectedCountry = selectedCountry;
                SelectedCountryId = selectedCountry.CountryID;
            }
        }

        // Обработчик нажатия Enter в текстовом поле
        private void txtManufacturerName_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;
                cbCountry.Focus();
            }
        }

        // Обработчик нажатия Enter в ComboBox
        private void cbCountry_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;
                btnSave_Click(sender, e);
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}