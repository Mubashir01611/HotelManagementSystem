using HotelAPI.IRepository.Base;
using HotelAPI.Repository.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelAPI.Controllers
{
    public class UserController : BaseController
    {
        private readonly IBaseRepository<Users> _baseRepository;

        public UserController(IBaseRepository<Users> baseRepository)
        {
            _baseRepository = baseRepository;
        }
    }
}
