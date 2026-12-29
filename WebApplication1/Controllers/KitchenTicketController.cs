using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class KitchenTicketController : AdminControllerBase
{
    private readonly IKitchenTicketBusiness _business;

    public KitchenTicketController(IKitchenTicketBusiness business) => _business = business;

    [HttpGet("GetAll")]
    public ActionResult GetAll([FromQuery] Guid employeeid) =>
        Run(() => _business.GetDataAll(employeeid));
}
