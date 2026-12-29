namespace Model
{
    public class LoginModel
    {
        public string eusername { get; set; }
        public string epassword { get; set; }
    }
    public class LoginResultModel
    {
        public Guid employeeid { get; set; }
        public string? employeename { get; set; }
        public string? employeepos { get; set; }
        public string? eusername { get; set; }
    }
    public class EmployeeLoginModel : LoginResultModel
    {
        // Chỉ dùng trong server để so mật khẩu, không trả về client
        public string? epassword { get; set; }
    }
}
