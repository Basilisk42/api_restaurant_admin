using Model;

namespace DAL
{
    public partial interface IKitchenTicketRepository
    {
        List<KitchenTicketModel> GetDataAll(Guid employeeid);
    }
}
