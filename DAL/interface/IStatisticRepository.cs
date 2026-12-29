using Model;

namespace DAL
{
    public partial interface IStatisticRepository
    {
        List<ProductSalesModel> GetProductSales(ProductSalesFilterModel model);
        List<IngredientUsageModel> GetIngredientUsage(IngredientUsageFilterModel model);
        List<EmployeeActivityModel> GetEmployeeActivity(EmployeeActivityFilterModel model);
    }
}
