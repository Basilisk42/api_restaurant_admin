using DAL;
using Model;

namespace BBL
{
    public partial class StockIssueBusiness : IStockIssueBusiness
    {
        private IStockIssueRepository _res;
        public StockIssueBusiness(IStockIssueRepository res)
        {
            _res = res;
        }
        public List<StockIssueModel> GetDataAll(Guid employeeid) => _res.GetDataAll(employeeid);
        public ResponseModel Search(StockIssueSearchModel model) => _res.Search(model);
        public StockIssueModel? GetDataByID(Guid stockissueid, Guid employeeid) => _res.GetDataByID(stockissueid, employeeid);
    }
}
