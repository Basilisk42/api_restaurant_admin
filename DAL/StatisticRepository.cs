using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class StatisticRepository : IStatisticRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public StatisticRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<ProductSalesModel> GetProductSales(ProductSalesFilterModel model) =>
            _dbHelper.Query<ProductSalesModel>("sp_statproductsales",
                model, CommandType.StoredProcedure).ToList();
        public List<IngredientUsageModel> GetIngredientUsage(IngredientUsageFilterModel model) =>
            _dbHelper.Query<IngredientUsageModel>("sp_statingredientusage",
                model, CommandType.StoredProcedure).ToList();
        public List<EmployeeActivityModel> GetEmployeeActivity(EmployeeActivityFilterModel model) =>
            _dbHelper.Query<EmployeeActivityModel>("sp_statemployeeactivity",
                model, CommandType.StoredProcedure).ToList();
    }
}
