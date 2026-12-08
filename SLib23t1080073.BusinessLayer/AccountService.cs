using SLib23t1080073.DataLayer.Interfaces;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.BusinessLayer
{
    public class AccountService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public AccountService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository
                ?? throw new Exception("Repository nhân viên không được để trống.");
        }

        public async Task<Employee> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Vui lòng nhập email đăng nhập.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Vui lòng nhập mật khẩu.");

            var employee = await _employeeRepository.GetByEmailAsync(email.Trim());

            if (employee == null || string.IsNullOrEmpty(employee.Password) || employee.Password != password)
                throw new Exception("Email hoặc mật khẩu không chính xác.");

            if (!employee.IsWorking)
                throw new Exception("Tài khoản nhân viên này đã ngừng làm việc và không thể đăng nhập.");

            return employee;
        }
    }
}

