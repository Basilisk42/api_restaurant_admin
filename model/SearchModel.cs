namespace Model
{
    public class OrderSearchModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string? orderstatus { get; set; }
        public string? ordertype { get; set; }
        public Guid? tableid { get; set; }
        public Guid? waiter { get; set; }
        public string? keyword { get; set; }
        public int page { get; set; } = 1;
        public int pagesize { get; set; } = 20;
    }
    public class InvoiceSearchModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public string? method { get; set; }
        public Guid? cashier { get; set; }
        public Guid? orderid { get; set; }
        public int page { get; set; } = 1;
        public int pagesize { get; set; } = 20;
    }
    public class StockReceiptSearchModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public Guid? ingredientid { get; set; }
        public string? keyword { get; set; }
        public int page { get; set; } = 1;
        public int pagesize { get; set; } = 20;
    }
    public class StockIssueSearchModel
    {
        public Guid employeeid { get; set; }
        public DateTime? fromdate { get; set; }
        public DateTime? todate { get; set; }
        public Guid? chef { get; set; }
        public Guid? ingredientid { get; set; }
        public Guid? orderid { get; set; }
        public int page { get; set; } = 1;
        public int pagesize { get; set; } = 20;
    }
}
