using Model;

namespace BBL
{
    public partial interface IKitchenTicketBusiness
    {
        List<KitchenTicketModel> GetDataAll(Guid employeeid);
    }
}
