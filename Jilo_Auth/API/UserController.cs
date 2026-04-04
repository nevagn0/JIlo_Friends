using Jilo_Auth.Application.Repository;
using Jilo_Auth.Infrastructure.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Jilo_Auth.API;


[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    
}