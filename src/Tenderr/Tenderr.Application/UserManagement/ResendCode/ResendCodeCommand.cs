using MediatR;
using Tenderr.Contracts.Auth;

namespace Tenderr.Application.UserManagement.ResendCode;



public record ResendCodeCommand(string Email) : IRequest<VerificationResponse>;
