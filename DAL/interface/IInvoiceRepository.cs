using Model;

namespace DAL
{
    public partial interface IInvoiceRepository
    {
        List<AdminInvoiceModel> GetDataAll(Guid employeeid);
        ResponseModel Search(InvoiceSearchModel model);
        AdminInvoiceModel? GetDataByID(Guid invoiceid, Guid employeeid);
    }
}
