using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfApp2.ApplicatinData
{
    public partial class Products : INotifyPropertyChanged
    {
        private bool _isExpensive;
        private bool _hasDiscount;
        private decimal? _discountPercent;
        private bool _isInStock;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public bool IsExpensive
        {
            get => _isExpensive;
            set { _isExpensive = value; OnPropertyChanged(); }
        }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public bool HasDiscount
        {
            get => _hasDiscount;
            set { _hasDiscount = value; OnPropertyChanged(); }
        }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public decimal? DiscountPercent
        {
            get => _discountPercent;
            set { _discountPercent = value; OnPropertyChanged(); }
        }

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public bool IsInStock
        {
            get => _isInStock;
            set { _isInStock = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}