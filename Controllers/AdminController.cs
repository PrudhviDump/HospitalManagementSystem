using HospitalManagementSystem.DTOs.Auth;
using HospitalManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")] // Only Admin can access
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AdminController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("create-doctor")]
        public async Task<IActionResult> CreateDoctor(CreateDoctorDto dto)
        {
            var doctor = await _authService.CreateDoctorAsync(dto);

            return Ok(new
            {
                doctor.Id,
                doctor.Name,
                doctor.Email,
                doctor.Specialization,
                Role = doctor.Role.ToString()
            });
        }
    }
}
