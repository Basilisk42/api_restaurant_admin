using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        // Lớp đọc dữ liệu: thêm recordcount để phân trang và cột JSON chi tiết
        private sealed class Row : AdminOrderModel
        {
            public long recordcount { get; set; }
            public string? json_items { get; set; }
        }
        private static AdminOrderModel? ToModel(Row? row) => row == null ? null : new AdminOrderModel
        {
            orderid = row.orderid,
            ordertype = row.ordertype,
            orderstatus = row.orderstatus,
            created_at = row.created_at,
            closed_at = row.closed_at,
            tableid = row.tableid,
            tablename = row.tablename,
            waiter = row.waiter,
            waitername = row.waitername,
            amount = row.amount,
            invoiceid = row.invoiceid,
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
        public OrderRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<AdminOrderModel> GetDataAll(Guid employeeid) =>
            _dbHelper.Query<Row>("sp_adminsearchorder",
                new { employeeid, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(x => ToModel(x)!).ToList();
        public ResponseModel Search(OrderSearchModel model) =>
            ToResponse(_dbHelper.Query<Row>("sp_adminsearchorder",
                model, CommandType.StoredProcedure).ToList(), model.page, model.pagesize);
        public AdminOrderModel? GetDataByID(Guid orderid, Guid employeeid) =>
            ToModel(_dbHelper.QueryFirstOrDefault<Row>("sp_adminsltorder",
                new { orderid, employeeid }, CommandType.StoredProcedure));
    }
}
