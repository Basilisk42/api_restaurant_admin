using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        // Lớp đọc dữ liệu: thêm recordcount để phân trang và cột JSON chi tiết
        private sealed class Row : AdminInvoiceModel
        {
            public long recordcount { get; set; }
            public string? json_items { get; set; }
        }
        private static AdminInvoiceModel? ToModel(Row? row) => row == null ? null : new AdminInvoiceModel
        {
            invoiceid = row.invoiceid,
            method = row.method,
            invoicedate = row.invoicedate,
            cashier = row.cashier,
            cashiername = row.cashiername,
            totalamount = row.totalamount,
            listjson_items = string.IsNullOrWhiteSpace(row.json_items)
                ? null
                : row.json_items.DeserializeObject<List<AdminOrderItemModel>>()
        };
        private static ResponseModel ToResponse(List<Row> rows, int page, int pagesize) => new ResponseModel
        {
            TotalItems = rows.Count > 0 ? rows[0].recordcount : 0,
            Page = page,
            PageSize = pagesize,
            Data = rows.Select(ToModel).ToList()
        };
        public InvoiceRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<AdminInvoiceModel> GetDataAll(Guid employeeid) =>
            _dbHelper.Query<Row>("sp_adminsearchinvoice",
                new { employeeid, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(x => ToModel(x)!).ToList();
        public ResponseModel Search(InvoiceSearchModel model) =>
            ToResponse(_dbHelper.Query<Row>("sp_adminsearchinvoice",
                model, CommandType.StoredProcedure).ToList(), model.page, model.pagesize);
        public AdminInvoiceModel? GetDataByID(Guid invoiceid, Guid employeeid) =>
            ToModel(_dbHelper.QueryFirstOrDefault<Row>("sp_adminsltinvoice",
                new { invoiceid, employeeid }, CommandType.StoredProcedure));
    }
}
