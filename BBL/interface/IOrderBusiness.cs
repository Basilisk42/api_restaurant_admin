using Model;

namespace BBL
{
    public partial interface IOrderBusiness
    {
        List<AdminOrderModel> GetDataAll(Guid employeeid);
        ResponseModel Search(OrderSearchModel model);
        AdminOrderModel? GetDataByID(Guid orderid, Guid employeeid);
    }
}
