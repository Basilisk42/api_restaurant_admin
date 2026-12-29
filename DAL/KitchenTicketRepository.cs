using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class KitchenTicketRepository : IKitchenTicketRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        public KitchenTicketRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<KitchenTicketModel> GetDataAll(Guid employeeid) =>
            _dbHelper.Query<KitchenTicketModel>("sp_adminsltkitchenticket",
                new { employeeid }, CommandType.StoredProcedure).ToList();
    }
}
