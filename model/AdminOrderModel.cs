namespace Model
{
    public class AdminOrderItemModel
    {
        public Guid? orderdetailid { get; set; }
        public Guid? orderid { get; set; }
        public string? itemname { get; set; }
        public string? modifiername { get; set; }
        public int quantity { get; set; }
        public int price { get; set; }
        public long amount { get; set; }
        public string? orderitemstatus { get; set; }
        public string? chefname { get; set; }
        public DateTime? starttime { get; set; }
        public DateTime? endtime { get; set; }
    }
    public class AdminOrderModel
    {
        public Guid orderid { get; set; }
        public string? ordertype { get; set; }
        public string? orderstatus { get; set; }
        public DateTime? created_at { get; set; }
        public DateTime? closed_at { get; set; }
        public Guid? tableid { get; set; }
        public string? tablename { get; set; }
        public Guid? waiter { get; set; }
        public string? waitername { get; set; }
        public long amount { get; set; }
        public Guid? invoiceid { get; set; }
        public List<AdminOrderItemModel>? listjson_items { get; set; }
    }
}
