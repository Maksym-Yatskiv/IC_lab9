using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVC
{
    public class ProductCostModel
    {
        public double MaterialCost { get; set; }
        public double Salary { get; set; }
        public double OtherCost { get; set; }

        public ProductCostModel(double materialCost, double salary, double otherCost)
        {
            MaterialCost = materialCost;
            Salary = salary;
            OtherCost = otherCost;
        }

        public double GetTotalCost()
        {
            return MaterialCost + Salary + OtherCost;
        }
    }
}
