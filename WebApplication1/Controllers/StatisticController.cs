using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class StatisticController : AdminControllerBase
{
    private readonly IStatisticBusiness _business;

    public StatisticController(IStatisticBusiness business) => _business = business;

    // Số lượng từng món đã bán và doanh thu
    [HttpGet("ProductSales")]
    public ActionResult ProductSales([FromQuery] ProductSalesFilterModel model) =>
        Run(() => _business.GetProductSales(model));

    // Món bán chạy nhất, mặc định 10 món
    [HttpGet("TopProducts")]
    public ActionResult TopProducts([FromQuery] ProductSalesFilterModel model) =>
        Run(() =>
        {
            model.top ??= 10;
            return _business.GetProductSales(model);
        });

    // Nguyên liệu khấu hao, thêm top để lấy những nguyên liệu dùng nhiều nhất
    [HttpGet("IngredientUsage")]
    public ActionResult IngredientUsage([FromQuery] IngredientUsageFilterModel model) =>
        Run(() => _business.GetIngredientUsage(model));

    // Độ chăm chỉ của nhân viên
    [HttpGet("EmployeeActivity")]
    public ActionResult EmployeeActivity([FromQuery] EmployeeActivityFilterModel model) =>
        Run(() => _business.GetEmployeeActivity(model));
}
