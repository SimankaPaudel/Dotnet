using Semester2class3.DTO.Request;
using Semester2class3.DTO.Response;

namespace Semester2class3.Implementation.Interface
{
    public interface IAuthInterface
    {
        public Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto);
        public Task<LoginResponseDto> LoginUserAsync(LoginDto loginDto);
    }
}
