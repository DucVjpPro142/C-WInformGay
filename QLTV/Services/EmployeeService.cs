using System.Collections.Generic;
using System.Linq;
using QLTV.Data;
using QLTV.Models;

namespace QLTV.Services
{
    public class EmployeeService : BaseService<Employee>
    {
        public List<Employee> GetAllOrdered()
        {
            using (LibraryDbContext db = new LibraryDbContext())
            {
                return db.Employees
                    .OrderBy(e => e.EmployeeName)
                    .ToList();
            }
        }
    }
}
