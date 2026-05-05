using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Semester2class3.Data.Entities;
using Semester2class3.Data;
using Semester2class3.DTO.Request;
using Semester2class3.DTO.Response;
using Semester2class3.Implementation.Interface;

namespace Semester2class3.Implementation.Services
{
    public class AuthService(UserManager<User> userManager, AppDbContext dbContext, SignInManager<User> signInManager) : IAuthInterface
    {
        public async Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto)
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var user = new User
                {
                    FirstName = registerUserDto.FirstName,
                    LastName = registerUserDto.LastName,
                    Email = registerUserDto.Email,
                    UserName = registerUserDto.Email,
                    PhoneNumber = registerUserDto.Phone,
                    Age = registerUserDto.Age,
                };

                var registerResult = await userManager.CreateAsync(user, registerUserDto.Password);
                if (!registerResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return new RegistrationResponse
                    {
                        Success = false,
                        Message = string.Join(", ", registerResult.Errors.Select(e => e.Description))
                    };
                }

                var roleResult = await userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return new RegistrationResponse
                    {
                        Success = false,
                        Message = string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    };
                }

                await transaction.CommitAsync();
                return new RegistrationResponse
                {
                    Success = true,
                    Message = "User registered successfully."
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new RegistrationResponse
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<LoginResponseDto> LoginUserAsync(LoginDto loginDto) // ✅ matches interface name
        {
            User? user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "User not found" 
                };
            }

            var signInResult = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true); // ✅ awaited + correct variable name
            if (!signInResult.Succeeded) 
            {
                return new LoginResponseDto
                {
                    Success = false,
                    Message = "Password didn't match"
                };
            }

            return new LoginResponseDto
            {
                Success = true,
                Message = "Login succeeded",
                Token = "" 
            };
        }
    }
}