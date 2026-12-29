using DAL;
using Model;

namespace BBL
{
    public partial class StockReceiptBusiness : IStockReceiptBusiness
    {
        private IStockReceiptRepository _res;
        public StockReceiptBusiness(IStockReceiptRepository res)
        {
            _res = res;
        }
        public List<StockReceiptModel> GetDataAll(Guid employeeid) => _res.GetDataAll(employeeid);
        public ResponseModel Search(StockReceiptSearchModel model) => _res.Search(model);
        public StockReceiptModel? GetDataByID(Guid receiptid, Guid employeeid) => _res.GetDataByID(receiptid, employeeid);
        public Guid Create(StockReceiptModel model) => _res.Create(model);
    }
}
