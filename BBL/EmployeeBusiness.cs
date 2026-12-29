using DAL;
using Model;

namespace BBL
{
    public partial class EmployeeBusiness : IEmployeeBusiness
    {
        private IEmployeeRepository _res;
        public EmployeeBusiness(IEmployeeRepository EmployeesGroupRes)
        {
            _res = EmployeesGroupRes;
        }
        public Guid Create(EmployeeModel model) => _res.Create(model);
        public bool Update(EmployeeModel model)
        {
            return _res.Update(model);
        }
        public LoginResultModel? Login(LoginModel model)
        {
            var employee = _res.GetByUsername(model.eusername);
            if (employee == null || employee.employeepos == "out"
                || employee.epassword != model.epassword)
            {
                return null;
            }
            return new LoginResultModel
            {
                employeeid = employee.employeeid,
                employeename = employee.employeename,
                employeepos = employee.employeepos,
                eusername = employee.eusername
            };
        }
        public List<EmployeeModel> GetDataAll()
        {
            return _res.GetDataAll();
        }
        public EmployeeModel GetByID(string id)
        {
            return _res.GetById(id);
        }
    }
}
