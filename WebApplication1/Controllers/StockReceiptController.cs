using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class StockReceiptController : AdminControllerBase
{
    private readonly IStockReceiptBusiness _business;

    public StockReceiptController(IStockReceiptBusiness business) => _business = business;

    [HttpPost("Create")]
    public ActionResult Create([FromBody] StockReceiptModel model) =>
        Run(() =>
        {
            var receiptid = _business.Create(model);
            return _business.GetDataByID(receiptid, model.employeeid);
        });

    [HttpGet("GetAll")]
    public ActionResult GetAll([FromQuery] Guid employeeid) =>
        Run(() => _business.GetDataAll(employeeid));

    [HttpGet("Search")]
    public ActionResult Search([FromQuery] StockReceiptSearchModel model) =>
        Run(() => _business.Search(model));

    [HttpGet("GetById/{id}")]
    public ActionResult GetById(Guid id, [FromQuery] Guid employeeid) =>
        Run(() => _business.GetDataByID(id, employeeid));
}
