namespace Model
{
    public class StockReceiptDtlModel
    {
        public Guid receiptdtlid { get; set; }
        public Guid ingredientid { get; set; }
        public string? ingredientname { get; set; }
        public decimal quantity { get; set; }
        public int price { get; set; }
    }
    public class StockReceiptModel
    {
        public Guid receiptid { get; set; }
        public DateTime receiptdate { get; set; }
        public Guid employeeid { get; set; }
        public string? employeename { get; set; }
        public string? supplier { get; set; }
        public string? note { get; set; }
        public decimal totalamount { get; set; }
        public List<StockReceiptDtlModel>? listjson_receiptdtl { get; set; }
    }
}
