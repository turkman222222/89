using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using WpfApp2.ApplicatinData;

namespace WpfApp2.Dialogs
{
    public partial class OrderStatusesDialog : Window, INotifyPropertyChanged
    {
        private OrderStatuses _originalStatus;
        private bool _isEditMode;

        public OrderStatuses NewStatus { get; private set; }

        private string _statusName;
        public string StatusName
        {
            get => _statusName;
            set { _statusName = value; OnPropertyChanged(); }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public string WindowTitle => _isEditMode ? "Редактирование статуса" : "Добавление статуса";

        public event PropertyChangedEventHandler PropertyChanged;

        public OrderStatusesDialog(OrderStatuses status = null)
        {
            InitializeComponent();
            DataContext = this;

            if (status == null)
            {
                _isEditMode = false;
                NewStatus = new OrderStatuses();
            }
            else
            {
                _isEditMode = true;
                _originalStatus = status;
                StatusName = status.StatusName;
                Description = status.Description;
            }
        }

        private bool Validate()
        {
            errorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(StatusName))
            {
                ShowError("Введите название статуса");
                txtStatusName.Focus();
                return false;
            }

            if (StatusName.Length > 50)
            {
                ShowError("Название статуса не должно превышать 50 символов");
                txtStatusName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(Description) && Description.Length > 255)
            {
                ShowError("Описание не должно превышать 255 символов");
                txtDescription.Focus();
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
                    NewStatus = new OrderStatuses
                    {
                        StatusName = StatusName,
                        Description = Description
                    };
                }
                else
                {
                    NewStatus = new OrderStatuses
                    {
                        StatusID = _originalStatus.StatusID,
                        StatusName = StatusName,
                        Description = Description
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