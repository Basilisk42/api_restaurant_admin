using DAL;
using Model;

namespace BBL
{
    public partial class InvoiceBusiness : IInvoiceBusiness
    {
        private IInvoiceRepository _res;
        public InvoiceBusiness(IInvoiceRepository res)
        {
            _res = res;
        }
        public List<AdminInvoiceModel> GetDataAll(Guid employeeid) => _res.GetDataAll(employeeid);
        public ResponseModel Search(InvoiceSearchModel model) => _res.Search(model);
        public AdminInvoiceModel? GetDataByID(Guid invoiceid, Guid employeeid) => _res.GetDataByID(invoiceid, employeeid);
    }
}
