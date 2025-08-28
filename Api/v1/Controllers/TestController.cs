using Microsoft.AspNetCore.Mvc;
using UnitOfWork.Data.DTO;
using UnitOfWork.Data.models;
using UnitOfWork.Interfaces.Services;

namespace UnitOfWork.Api.v1.Controllers;
[Route("api/v1/[controller]")]
public class TestController:ControllerBase
{
    private readonly IUserService _userService;
    public TestController(IUserService userService)
    {
        _userService = userService;
    }
    [HttpGet("GetUsers")]
    public async Task<IEnumerable<User>> GetUsers()
    {
        return await _userService.GetUsers();
    }
    [HttpGet("GetUserById/{id}")]
    public async Task<User?> GetUser(int id)
    {
        return await _userService.GetUser(id);
    }

    [HttpPost("CreateUser")]
    public async Task<IActionResult> CreateUser(UserPostDto user)
    {
        await _userService.CreateUser(user);
        return Ok();
    }
}