using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVP
{
    public class ProductCostModel: IProductCostModel
    {
        public double MaterialCost { get; set; }
        public double Salary { get; set; }
        public double OtherCost { get; set; }

        public ProductCostModel()
        {
            MaterialCost = 0;
            Salary = 0;
            OtherCost = 0;
        }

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
