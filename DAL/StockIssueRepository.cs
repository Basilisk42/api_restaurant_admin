using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class StockIssueRepository : IStockIssueRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        // Lớp đọc dữ liệu: thêm recordcount để phân trang và cột JSON chi tiết
        private sealed class Row : StockIssueModel
        {
            public long recordcount { get; set; }
            public string? json_issuedtl { get; set; }
        }
        private static StockIssueModel? ToModel(Row? row) => row == null ? null : new StockIssueModel
        {
            stockissueid = row.stockissueid,
            issuedate = row.issuedate,
            ticketid = row.ticketid,
            chef = row.chef,
            chefname = row.chefname,
            orderid = row.orderid,
            itemname = row.itemname,
            modifiername = row.modifiername,
            quantity = row.quantity,
            listjson_issuedtl = string.IsNullOrWhiteSpace(row.json_issuedtl)
                ? null
                : row.json_issuedtl.DeserializeObject<List<StockIssueDtlModel>>()
        };
        private static ResponseModel ToResponse(List<Row> rows, int page, int pagesize) => new ResponseModel
        {
            TotalItems = rows.Count > 0 ? rows[0].recordcount : 0,
            Page = page,
            PageSize = pagesize,
            Data = rows.Select(ToModel).ToList()
        };
        public StockIssueRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<StockIssueModel> GetDataAll(Guid employeeid) =>
            _dbHelper.Query<Row>("sp_adminsearchstockissue",
                new { employeeid, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(x => ToModel(x)!).ToList();
        public ResponseModel Search(StockIssueSearchModel model) =>
            ToResponse(_dbHelper.Query<Row>("sp_adminsearchstockissue",
                model, CommandType.StoredProcedure).ToList(), model.page, model.pagesize);
        public StockIssueModel? GetDataByID(Guid stockissueid, Guid employeeid) =>
            ToModel(_dbHelper.QueryFirstOrDefault<Row>("sp_adminsltstockissue",
                new { stockissueid, employeeid }, CommandType.StoredProcedure));
    }
}
