using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class StockReceiptRepository : IStockReceiptRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        // Lớp đọc dữ liệu: thêm recordcount để phân trang và cột JSON chi tiết
        private sealed class Row : StockReceiptModel
        {
            public long recordcount { get; set; }
            public string? json_receiptdtl { get; set; }
        }
        private static StockReceiptModel? ToModel(Row? row) => row == null ? null : new StockReceiptModel
        {
            receiptid = row.receiptid,
            receiptdate = row.receiptdate,
            employeeid = row.employeeid,
            employeename = row.employeename,
            supplier = row.supplier,
            note = row.note,
            totalamount = row.totalamount,
            listjson_receiptdtl = string.IsNullOrWhiteSpace(row.json_receiptdtl)
                ? null
                : row.json_receiptdtl.DeserializeObject<List<StockReceiptDtlModel>>()
        };
        private static ResponseModel ToResponse(List<Row> rows, int page, int pagesize) => new ResponseModel
        {
            TotalItems = rows.Count > 0 ? rows[0].recordcount : 0,
            Page = page,
            PageSize = pagesize,
            Data = rows.Select(ToModel).ToList()
        };
        public StockReceiptRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<StockReceiptModel> GetDataAll(Guid employeeid) =>
            _dbHelper.Query<Row>("sp_adminsearchstockreceipt",
                new { employeeid, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(x => ToModel(x)!).ToList();
        public ResponseModel Search(StockReceiptSearchModel model) =>
            ToResponse(_dbHelper.Query<Row>("sp_adminsearchstockreceipt",
                model, CommandType.StoredProcedure).ToList(), model.page, model.pagesize);
        public StockReceiptModel? GetDataByID(Guid receiptid, Guid employeeid) =>
            ToModel(_dbHelper.QueryFirstOrDefault<Row>("sp_adminsltstockreceipt",
                new { receiptid, employeeid }, CommandType.StoredProcedure));
        public Guid Create(StockReceiptModel model) =>
            _dbHelper.ExecuteScalar<Guid>("sp_createstockreceipt",
                new
                {
                    model.employeeid,
                    model.supplier,
                    model.note,
                    listjson_receiptdtl = model.listjson_receiptdtl == null
                        ? "[]"
                        : MessageConvert.SerializeObject(model.listjson_receiptdtl)
                }, CommandType.StoredProcedure);
    }
}
