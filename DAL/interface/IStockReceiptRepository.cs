using Model;

namespace DAL
{
    public partial interface IStockReceiptRepository
    {
        List<StockReceiptModel> GetDataAll(Guid employeeid);
        ResponseModel Search(StockReceiptSearchModel model);
        StockReceiptModel? GetDataByID(Guid receiptid, Guid employeeid);
        Guid Create(StockReceiptModel model);
    }
}
