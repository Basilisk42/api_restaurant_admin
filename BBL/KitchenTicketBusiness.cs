using DAL;
using Model;

namespace BBL
{
    public partial class KitchenTicketBusiness : IKitchenTicketBusiness
    {
        private IKitchenTicketRepository _res;
        public KitchenTicketBusiness(IKitchenTicketRepository res)
        {
            _res = res;
        }
        public List<KitchenTicketModel> GetDataAll(Guid employeeid) => _res.GetDataAll(employeeid);
    }
}
