using Model;

namespace BBL
{
    public partial interface IInvoiceBusiness
    {
        List<AdminInvoiceModel> GetDataAll(Guid employeeid);
        ResponseModel Search(InvoiceSearchModel model);
        AdminInvoiceModel? GetDataByID(Guid invoiceid, Guid employeeid);
    }
}
