namespace Model
{
    public class StockIssueDtlModel
    {
        public Guid ingredientid { get; set; }
        public string? ingredientname { get; set; }
        public decimal quantity { get; set; }
    }
    public class StockIssueModel
    {
        public Guid stockissueid { get; set; }
        public DateTime? issuedate { get; set; }
        public Guid? ticketid { get; set; }
        public Guid? chef { get; set; }
        public string? chefname { get; set; }
        public Guid? orderid { get; set; }
        public string? itemname { get; set; }
        public string? modifiername { get; set; }
        public int? quantity { get; set; }
        public List<StockIssueDtlModel>? listjson_issuedtl { get; set; }
    }
}
