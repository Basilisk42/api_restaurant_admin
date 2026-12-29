using DAL;
using Model;

namespace BBL
{
    public partial class StatisticBusiness : IStatisticBusiness
    {
        private IStatisticRepository _res;
        public StatisticBusiness(IStatisticRepository res)
        {
            _res = res;
        }
        public List<ProductSalesModel> GetProductSales(ProductSalesFilterModel model) => _res.GetProductSales(model);
        public List<IngredientUsageModel> GetIngredientUsage(IngredientUsageFilterModel model) => _res.GetIngredientUsage(model);
        public List<EmployeeActivityModel> GetEmployeeActivity(EmployeeActivityFilterModel model) => _res.GetEmployeeActivity(model);
    }
}
