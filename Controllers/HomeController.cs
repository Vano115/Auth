using System.Diagnostics;
using Auth.Models;
using Auth.Models.Entityes.ViewModels;
using Auth.Models.Entityes;
using Microsoft.AspNetCore.Mvc;
using Auth.Middleware;
using System.Security.Authentication;
using Auth.Models.Db.Repositories;
using AutoMapper;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Auth.Filters;

namespace Auth.Controllers
{
    // Подключение фильтра в контроллер
    [ExceptionHandler]
    [ApiController]
    [Route("[controller]")]
    public class HomeController : Controller
    {
        private Auth.Middleware.ILogger _logger;
        private readonly IUserRepository _userRepository;
        private IMapper _mapper;

        public HomeController(Middleware.ILogger logger, IUserRepository repository, IMapper mapper)
        {
            _logger = logger;
            _userRepository = repository;
            _mapper = mapper;

            logger.WriteEvent("Сообщение о событии в программе");
            logger.WriteError("Сообщение об ошибки в программе");

        }

        [HttpGet]
        public User GetUser()
        {
            Role user = new Role() { Name = "user"};
            return new User()
            {
                Id = Guid.NewGuid(),
                Name = "Иван",
                LastName = "Иванов",
                Email = "ivan@gmail.com",
                Password = "11111122222qq",
                Login = "ivanov",
                Role = user
            };
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        [Route("viewmodel")]
        public UserViewModel GetUserViewModel()
        {
            User user = GetUser();

            UserViewModel userViewModel = new UserViewModel(user);

            return userViewModel;
        }
        

        [HttpGet]
        [Route("authenticate")]
        public async Task<UserViewModel> Authenticate(string login, string password)
        {
            if (String.IsNullOrEmpty(login) ||
              String.IsNullOrEmpty(password))
                throw new ArgumentNullException("Запрос не корректен");

            User user = _userRepository.GetByLogin(login);

            if (user is null)
                throw new AuthenticationException("Пользователь на найден");

            if (user.Password != password)
                throw new AuthenticationException("Введенный пароль не корректен");

            var climes = new List<Claim>
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, user.Login),
                new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role.Name)
            };

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(
                climes, 
                "AppCookie", 
                ClaimsIdentity.DefaultNameClaimType,
                ClaimsIdentity.DefaultRoleClaimType);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(claimsIdentity));

            _logger.WriteEvent(user.Name);

            return _mapper.Map<UserViewModel>(user);
        }
    }
}
