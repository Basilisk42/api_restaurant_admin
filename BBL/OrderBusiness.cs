using DAL;
using Model;

namespace BBL
{
    public partial class OrderBusiness : IOrderBusiness
    {
        private IOrderRepository _res;
        public OrderBusiness(IOrderRepository res)
        {
            _res = res;
        }
        public List<AdminOrderModel> GetDataAll(Guid employeeid) => _res.GetDataAll(employeeid);
        public ResponseModel Search(OrderSearchModel model) => _res.Search(model);
        public AdminOrderModel? GetDataByID(Guid orderid, Guid employeeid) => _res.GetDataByID(orderid, employeeid);
    }
}
