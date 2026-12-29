using Model;

namespace DAL
{
    public partial interface IOrderRepository
    {
        List<AdminOrderModel> GetDataAll(Guid employeeid);
        ResponseModel Search(OrderSearchModel model);
        AdminOrderModel? GetDataByID(Guid orderid, Guid employeeid);
    }
}
