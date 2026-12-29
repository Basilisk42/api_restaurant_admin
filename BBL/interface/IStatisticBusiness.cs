using Model;

namespace BBL
{
    public partial interface IStatisticBusiness
    {
        List<ProductSalesModel> GetProductSales(ProductSalesFilterModel model);
        List<IngredientUsageModel> GetIngredientUsage(IngredientUsageFilterModel model);
        List<EmployeeActivityModel> GetEmployeeActivity(EmployeeActivityFilterModel model);
    }
}
