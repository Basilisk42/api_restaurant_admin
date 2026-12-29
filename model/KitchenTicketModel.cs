namespace Model
{
    public class KitchenTicketModel
    {
        public Guid ticketid { get; set; }
        public Guid? orderdetailid { get; set; }
        public Guid? orderid { get; set; }
        public string? itemname { get; set; }
        public string? modifiername { get; set; }
        public int? quantity { get; set; }
        public string? orderitemstatus { get; set; }
        public Guid? chef { get; set; }
        public string? chefname { get; set; }
        public DateTime? starttime { get; set; }
        public DateTime? endtime { get; set; }
    }
}
