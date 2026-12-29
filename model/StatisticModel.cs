namespace Model
{
    public class ProductSalesFilterModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string? itemtype { get; set; }
        public int? top { get; set; }
    }
    public class IngredientUsageFilterModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public int? top { get; set; }
    }
    public class EmployeeActivityFilterModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string? employeepos { get; set; }
    }
    public class ProductSalesModel
    {
        public Guid itemid { get; set; }
        public string? itemname { get; set; }
        public string? itemtype { get; set; }
        public int soldquantity { get; set; }
        public long revenue { get; set; }
    }
    public class IngredientUsageModel
    {
        public Guid ingredientid { get; set; }
        public string? ingredientname { get; set; }
        public decimal usedquantity { get; set; }
        public decimal receivedquantity { get; set; }
        public decimal totalused { get; set; }
    }
    public class EmployeeActivityModel
    {
        public Guid employeeid { get; set; }
        public string? employeename { get; set; }
        public string? employeepos { get; set; }
        public int activedays { get; set; }
        public int ordercount { get; set; }
        public int dishcount { get; set; }
        public int completeddishcount { get; set; }
        public decimal? averagedishminutes { get; set; }
        public int invoicecount { get; set; }
        public int totalactivity { get; set; }
    }
}
