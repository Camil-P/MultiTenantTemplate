using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.VerifyEmail;


public record VerifyEmailCommand(string Email, string Code) : IRequest<VerificationResponse>;
