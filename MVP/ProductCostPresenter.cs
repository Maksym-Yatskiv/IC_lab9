using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVP
{
    internal class ProductCostPresenter
    {
        private readonly IProductCostView view;
        private readonly IProductCostModel model;
        public ProductCostPresenter(IProductCostView view, IProductCostModel model)
        {
            this.view = view;
            this.model = model;
        }

        public void LoadProductCost(double a, double b, double c)
        {
            var  totalCost = new ProductCostModel(a, b, c);
            view.SetTotalCost(totalCost.GetTotalCost());
        }
    }
}
