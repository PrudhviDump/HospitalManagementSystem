using HospitalManagementSystem.DTOs.Auth;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegisterPatientAsync(PatientRegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
        Task<User> CreateDoctorAsync(CreateDoctorDto dto);

    }
}
