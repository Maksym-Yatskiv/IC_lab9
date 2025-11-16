using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVC;

namespace MVC
{
    public class ProductCostModelController
    {
        public double Calculate(double a, double b, double c)
        {
            ProductCostModel totalCost = new(a, b, c);
            return totalCost.GetTotalCost();
        }
    }
}
