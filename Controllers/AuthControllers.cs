using Microsoft.AspNetCore.Mvc;
using SmartQueue.Data;
using SmartQueue.DTOs;
using SmartQueue.Helpers;
using SmartQueue.Models;

namespace SmartQueue.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public AuthController(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("login")]

        public IActionResult login([FromBody] LoginRequest request)
        {
            var response = new ApiResponse<object>();

            var user = _context.Users
                .FirstOrDefault(u => u.Email == request.Email
                                &&  u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new ApiResponse<Object>
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Data = null
                });
            }

            var patient = _context.Patients
                .FirstOrDefault(p => p.UserID == user.UserID);

            var  token = _jwtHelper.GenerateToken(user, patient?.PatientID);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Login successful.",
                Data = new
                {
                    user.UserID,
                    PatientID = patient?.PatientID,
                    PatientName = patient?.FullName,
                    user.Email,
                    user.Role,
                    Token = token
                }
            });
        }
    }
}