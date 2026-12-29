using Model;

namespace BBL
{
    public partial interface IStockIssueBusiness
    {
        List<StockIssueModel> GetDataAll(Guid employeeid);
        ResponseModel Search(StockIssueSearchModel model);
        StockIssueModel? GetDataByID(Guid stockissueid, Guid employeeid);
    }
}
