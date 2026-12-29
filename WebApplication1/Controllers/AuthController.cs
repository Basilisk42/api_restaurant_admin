using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IEmployeeBusiness _business;

    public AuthController(IEmployeeBusiness business) => _business = business;

    // Kiểm tra thông tin đăng nhập, sau này gateway sẽ gọi tới đây
    [HttpPost("login")]
    public ActionResult<LoginResultModel> Login([FromBody] LoginModel model)
    {
        var employee = _business.Login(model);
        return employee == null
            ? Unauthorized("Sai tên đăng nhập hoặc mật khẩu.")
            : Ok(employee);
    }
}
