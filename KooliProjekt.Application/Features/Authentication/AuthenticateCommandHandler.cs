using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Authentication
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private const string InvalidCredentialsError = "Invalid e-mail or password.";

        private readonly ICustomerRepository _customerRepository;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(
            ICustomerRepository customerRepository,
            JwtTokenBuilder tokenBuilder)
        {
            _customerRepository = customerRepository;
            _tokenBuilder = tokenBuilder;
        }

        public async Task<OperationResult<string>> Handle(
            AuthenticateCommand request,
            CancellationToken cancellationToken)
        {
            var response = new OperationResult<string>();

            var customers = await _customerRepository.ListAsync(1, int.MaxValue);
            var user = customers.Results.FirstOrDefault(
                u => u.CustomerName == request.UserName);

            if (user == null || !PasswordHelper.Verify(request.Password, user.PasswordHash))
            {
                response.AddError(InvalidCredentialsError);
                return response;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.CustomerName)
            };

            if (user.IsAdmin)
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            else
                claims.Add(new Claim(ClaimTypes.Role, "User"));

            response.Value = _tokenBuilder.GenerateToken(claims.ToArray());

            return response;
        }
    }
}