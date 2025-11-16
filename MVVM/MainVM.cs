using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MVVM
{
    class MainVM : INotifyPropertyChanged
    {
        private double _materialCost;
        private double _salary;
        private double _otherCost;

        private double result;

        public double MaterialCost
        {
            get { return _materialCost; }
            set
            {
                _materialCost = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        public double Salary
        {
            get { return _salary; }
            set
            {
                _salary = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        public double OtherCost
        {
            get { return _otherCost; }
            set
            {
                _otherCost = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        public double Result
        {
            get 
            {
                var totalCost = new ProductCostModel(MaterialCost, Salary, OtherCost).GetTotalCost();
                return totalCost;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
