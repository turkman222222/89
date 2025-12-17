using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfApp2.ApplicatinData;

namespace WpfApp2
{
    public class CartItem : INotifyPropertyChanged
    {
        private Products _product;
        private int _quantity;

        public Products Product
        {
            get => _product;
            set
            {
                _product = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalPrice));
            }
        }

        public decimal TotalPrice => Product?.Price * Quantity ?? 0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}