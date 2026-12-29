using Model;

namespace DAL
{
    public partial interface IStockIssueRepository
    {
        List<StockIssueModel> GetDataAll(Guid employeeid);
        ResponseModel Search(StockIssueSearchModel model);
        StockIssueModel? GetDataByID(Guid stockissueid, Guid employeeid);
    }
}
