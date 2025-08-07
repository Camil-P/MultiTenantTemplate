using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Tenderr.Application.Common.Interfaces.Mail;
using Tenderr.Application.UserManagement.ChangePassword;
using Tenderr.Application.UserManagement.ForgotPassword;
using Tenderr.Application.UserManagement.LoginUser;
using Tenderr.Application.UserManagement.GoogleLogin;
using Tenderr.Application.UserManagement.RegisterUser;
using Tenderr.Application.UserManagement.ResendCode;
using Tenderr.Application.UserManagement.ResendPasswordCode;
using Tenderr.Application.UserManagement.ResetPassword;
using Tenderr.Application.UserManagement.VerifyEmail;
using Tenderr.Contracts.Auth;
using AuthResponse = Tenderr.Contracts.Auth.AuthResponse;

namespace Tenderr.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator, IMailService mailService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterUserCommand command)
    {
        // MediatR handles dispatching the command to the appropriate handler based on the command and result type 
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        // Return success response with tokens
        return Ok(new
        {
            message = result.Message,
            userId = result.UserId,
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken,
            tokenExpiry = result.TokenExpiry
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginUserCommand command)
    {
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            message = result.Message,
            userId = result.UserId,
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken,
            tokenExpiry = result.TokenExpiry
        });
    }

    [HttpGet("google-login")]
    public IActionResult GoogleLogin()
    {
        var authenticationProperties = new AuthenticationProperties
        {
            RedirectUri = Url.Action("GoogleCallback")
        };

        return Challenge(authenticationProperties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("google-callback")]
    public async Task<IActionResult> GoogleCallback()
    {
        var authenticateResult = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);

        if (!authenticateResult.Succeeded)
        {
            return BadRequest(new { message = "Google authentication failed" });
        }

        // If we add more providers, we should be creating a service for this!
        var claims = authenticateResult.Principal.Claims;
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var googleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(googleId))
        {
            return BadRequest(new { message = "Required information not provided by Google" });
        }

        var command = new GoogleLoginCommand(email, name, googleId);
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new
        {
            message = result.Message,
            userId = result.UserId,
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken,
            tokenExpiry = result.TokenExpiry
        });
    }
    
    [Authorize] 
    [HttpPost("change-password")]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        var command = new ChangePasswordCommand(
            userId,
            request.CurrentPassword,
            request.NewPassword,
            request.ConfirmNewPassword
        );

        var result = await mediator.Send(command);
        
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }
    
    [HttpPost("verify-email")]
    public async Task<ActionResult<VerificationResponse>> VerifyEmail([FromBody] VerifyEmailCommand command)
    {
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }

    [HttpPost("resend-email-code")]
    public async Task<ActionResult<VerificationResponse>> ResendCode([FromBody] ResendCodeCommand command)
    {
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }

        return Ok(new { message = result.Message });
    }
    
    [HttpPost("forgot-password")]
    public async Task<ActionResult<PasswordResetResponse>> ForgotPassword([FromBody] ForgotPasswordCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(new { message = result.Message });
    }

    [HttpPost("resend-password-code")]
    public async Task<ActionResult<PasswordResetResponse>> ResendPasswordCode([FromBody] ResendPasswordCodeCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(new { message = result.Message });
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<PasswordResetResponse>> ResetPassword([FromBody] ResetPasswordCommand command)
    {
        var result = await mediator.Send(command);
        if (!result.IsSuccess)
        {
            return BadRequest(new { message = result.Message });
        }
        return Ok(new { message = result.Message });
    }

    [Authorize]
    [HttpPost("test-auth")]
    public IActionResult TestAuth([FromQuery] string to)
        => Ok(new { message = "Test auth sent successfully. " + to });

    [HttpPost("test-mail")]
    public async Task<IActionResult> TestMail([FromQuery] string to, [FromQuery] string subject, [FromQuery] string body)
    {
        var success = await mailService.SendEmailAsync(to, subject, body);
        return success ? Ok(new { message = "Test mail sent successfully." }) : StatusCode(500, new { message = "Failed to send test mail." });
    }
}
