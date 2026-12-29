using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace api_restaurant_admin.Controllers;
public abstract class AdminControllerBase : ControllerBase
{
    // 50040: không phải admin; từ 50000 trở lên: lỗi nghiệp vụ trong stored procedure
    protected ActionResult Run<T>(Func<T> action)
    {
        try
        {
            var result = action();
            return result == null ? NotFound("Không tìm thấy dữ liệu.") : Ok(result);
        }
        catch (SqlException ex) when (ex.Number == 50040)
        {
            return StatusCode(StatusCodes.Status403Forbidden, ex.Message);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return BadRequest(ex.Message);
        }
    }
}
