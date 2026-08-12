using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Identity.Users.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Identity.Entities;

namespace ClassScheduler.Application.Identity.Users.Commands
{
    public sealed record LoginCommand(string Email, string Password);
    public sealed record LoginResult(string AccessToken, string RefreshToken);

    public sealed class LoginCommandHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenProvider _tokenProvider;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;

        public LoginCommandHandler(IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenProvider tokenProvider,
            IRefreshTokenRepository refreshTokenRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenProvider = tokenProvider;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResult> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
        {
            User? user = await _userRepository.GetByEmailAsync(new Email(command.Email), cancellationToken);

            if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
                throw new UnauthorizedException(UserErrors.InvalidCredentials);

            string accessToken = _tokenProvider.GenerateAccessToken(user);
            string rawRefreshToken = _tokenProvider.GenerateRefreshTokenValue();
            string refreshTokenHash = _tokenProvider.HashRefreshToken(rawRefreshToken);

            var refreshToken = new RefreshToken(user.Id, refreshTokenHash, DateTime.UtcNow.AddHours(24));

            await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new LoginResult(accessToken, rawRefreshToken);
        }
    }
}
