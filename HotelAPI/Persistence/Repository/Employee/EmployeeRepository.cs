using HotelAPI.DBC;
using HotelAPI.IRepository.Employee;
using HotelAPI.Repository.Base;

namespace HotelAPI.Repository.Employee
{
    public class EmployeeRepository : BaseRepository<Employees>, IEmployeeRepository
    {
        public EmployeeRepository(DataContext context) : base(context)
        {
        }
    }
}
