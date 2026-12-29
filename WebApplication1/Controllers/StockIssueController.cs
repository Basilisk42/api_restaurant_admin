using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class StockIssueController : AdminControllerBase
{
    private readonly IStockIssueBusiness _business;

    public StockIssueController(IStockIssueBusiness business) => _business = business;

    [HttpGet("GetAll")]
    public ActionResult GetAll([FromQuery] Guid employeeid) =>
        Run(() => _business.GetDataAll(employeeid));

    [HttpGet("Search")]
    public ActionResult Search([FromQuery] StockIssueSearchModel model) =>
        Run(() => _business.Search(model));

    [HttpGet("GetById/{id}")]
    public ActionResult GetById(Guid id, [FromQuery] Guid employeeid) =>
        Run(() => _business.GetDataByID(id, employeeid));
}
