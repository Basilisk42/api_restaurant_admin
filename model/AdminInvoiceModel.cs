namespace Model
{
    public class AdminInvoiceModel
    {
        public Guid invoiceid { get; set; }
        public string? method { get; set; }
        public DateTime invoicedate { get; set; }
        public Guid? cashier { get; set; }
        public string? cashiername { get; set; }
        public long totalamount { get; set; }
        public List<AdminOrderItemModel>? listjson_items { get; set; }
    }
}
