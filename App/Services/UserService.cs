using App.Consts;
using App.Data;
using App.Dto;
using App.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace App.Services;

public interface IUserService
{
    string GetUserName(int id);

    Task<AuthResponse> Login(LoginDto dto);

    Task Logout();

    Task<User> Register(CreateUserDto dto);
}

public class UserService(
    UserManager<User> userManager,
    AppDbContext context,
    SignInManager<User> signInManager,
    ITokenService tokenService) : IUserService
{
    public string GetUserName(int id)
    {
        var user = context.Users.AsNoTracking().FirstOrDefault(u => u.Id == id);

        if (user == null)
            throw new BusinessRuleException("User not found", 404);

        return user.UserName!;
    }

    public async Task<AuthResponse> Login(LoginDto dto)
    {
        var user = await CheckLogin(dto);

        var token = await tokenService.CreateJwtToken(user);

        var response = new AuthResponse
        {
            Token = token,
            UserId = user.Id,
            User = user
        };

        return response;
    }

    private async Task<User> CheckLogin(LoginDto dto)
    {
        var usernameEmail = dto.UsernameEmail.Trim();

        var user = await context.Users
            .Where(u => u.NormalizedEmail == usernameEmail.ToUpper() ||
                        u.NormalizedUserName == usernameEmail.ToUpper())
            .FirstOrDefaultAsync();

        if (user == null)
        {
            throw new BusinessRuleException("Unable to Log In", StatusCodes.Status400BadRequest);
        }


        var result = await signInManager.PasswordSignInAsync(user, dto.Password, false, true);

        if (result.IsLockedOut)
        {
            // firebaseService + emailService

            throw new BusinessRuleException("Account is temporarily locked. Please try again later.",
                StatusCodes.Status423Locked);
        }

        if (!result.Succeeded)
        {
            throw new BusinessRuleException("Invalid login attempt", 400);
        }

        if (dto.Fcm != null)
        {
            user.Fcm = dto.Fcm;

            await context.SaveChangesAsync();
        }

        await userManager.ResetAccessFailedCountAsync(user);

        await userManager.SetLockoutEndDateAsync(user, null);

        return user;
    }

    public async Task Logout()
    {
        await signInManager.SignOutAsync();
    }

    public async Task<User> Register(CreateUserDto dto)
    {
        var phoneNumber = dto.PhoneNumber.Trim();
        var email = dto.Email.Trim();
        var password = dto.Password.Trim();
        var userName = dto.UserName.Trim();

        var isNameExists = await IsNameExists(userName);

        if (isNameExists)
        {
            throw new BusinessRuleException("UserName already exist, Please Login",
                StatusCodes.Status409Conflict);
        }

        var isEmailExists = await IsEmailExists(email);

        if (isEmailExists)
        {
            throw new BusinessRuleException("Email Already Exists, Please Login",
                StatusCodes.Status409Conflict);
        }

        var isPhoneExists = await IsPhoneNumberExists(phoneNumber);

        if (isPhoneExists)
        {
            throw new BusinessRuleException("PhoneNumber Already Exists, Please Login",
                StatusCodes.Status409Conflict);
        }

        var user = new User
        {
            UserName = userName,
            Email = email,
            PhoneNumber = phoneNumber
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));

            throw new BusinessRuleException($"Password validation failed: {errors}",
                StatusCodes.Status409Conflict);
        }

        await userManager.AddToRoleAsync(user, Roles.Customer);

        return user;
    }

    // public async Task<User> Update(UpdateUserDto dto)
    // {
    //     try
    //     {
    //         var id = dto.Id;
    //         var firstName = dto.FirstName?.Trim();
    //         var lastName = dto.LastName?.Trim();
    //         var phoneNumber = dto.PhoneNumber?.Trim();
    //         var password = dto.Password?.Trim();
    //         var oldPassword = dto.OldPassword?.Trim();
    //
    //         var user = await userManager.FindByIdAsync(id.ToString());
    //
    //         if (user == null)
    //         {
    //             response.Error = "User Not Found";
    //
    //             return response;
    //         }
    //
    //         // var updatedUser = mapper.Map(dto, user);
    //
    //         if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(oldPassword))
    //         {
    //             // await userManager.RemovePasswordAsync(user);
    //             // user.PasswordHash = userManager.PasswordHasher.HashPassword(user, dto.Password);
    //
    //             var result = await userManager.ChangePasswordAsync(user, oldPassword, password);
    //
    //             if (!result.Succeeded)
    //             {
    //                 var errors = string.Join(", ", result.Errors.Select(e => e.Description));
    //
    //                 response.Error = $"{errors}";
    //
    //                 return response;
    //             }
    //         }
    //
    //         if (firstName != null || lastName != null)
    //         {
    //             var fr = firstName ?? user.FirstName;
    //
    //             var ln = lastName ?? user.LastName;
    //
    //             var isNameExists = await IsNameExists(fr, ln, id);
    //
    //             if (isNameExists)
    //             {
    //                 response.Error = "Firstname and Lastname already exist, Please Login";
    //
    //                 return response;
    //             }
    //
    //             if (firstName != null)
    //             {
    //                 user.FirstName = firstName;
    //             }
    //
    //             if (lastName != null)
    //             {
    //                 user.LastName = lastName;
    //             }
    //         }
    //
    //         if (phoneNumber != null)
    //         {
    //             var isPhoneExists = await IsPhoneNumberExists(phoneNumber, id);
    //
    //             if (isPhoneExists)
    //             {
    //                 response.Error = "PhoneNumber Already Exists, Please Login";
    //
    //                 return response;
    //             }
    //
    //             user.PhoneNumber = phoneNumber;
    //         }
    //
    //         await userManager.UpdateAsync(user);
    //
    //         response.Result = mapper.Map<GetUserDto>(user);
    //     }
    //     catch (Exception e)
    //     {
    //         response.Error = e.Message + "\n";
    //
    //         return response;
    //     }
    //
    //     response.Success = true;
    //
    //     return response;
    // }

    private async Task<bool> IsNameExists(string userName, int? userId = null)
    {
        return await context.Users.AnyAsync(u =>
            u.NormalizedUserName == userName.ToUpper() &&
            (userId == null || u.Id != userId));
    }

    private async Task<bool> IsPhoneNumberExists(string phoneNumber, int? userId = null)
    {
        return await context.Users.AnyAsync(u =>
            u.PhoneNumber == phoneNumber && (userId == null || u.Id != userId));
    }

    private async Task<bool> IsEmailExists(string email, int? userId = null)
    {
        return await context.Users.AnyAsync(u =>
            u.NormalizedEmail == email.ToUpper() && (userId == null || u.Id != userId));
    }
}