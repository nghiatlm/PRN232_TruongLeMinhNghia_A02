
using FUNewsManagementSystem.Common.Requests;
using FUNewsManagementSystem.Repository.Models;
using FUNewsManagementSystem.Repository.Repositories;

namespace FUNewsManagementSystem.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly ISystemAccountRepository _accountRepository;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(ISystemAccountRepository accountRepository, IPasswordHasher passwordHasher)
        {
            _accountRepository = accountRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<SystemAccount> Login(LoginRequest request)
        {
            try
            {
                var account = await _accountRepository.GetByEmail(request.Email);
                if (account == null) throw new Exception("Email not exist");
                bool checkPass = _passwordHasher.VerifyPassword(request.Password, account.AccountPassword);
                if (!checkPass)
                {
                    throw new Exception("Password invalid");
                }
                return account ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<bool> Register(RegisterRequest request)
        {
            try
            {
                var account = await _accountRepository.GetByEmail(request.AccountEmail);
                if (account != null) throw new Exception("Email already exists");
                account = new SystemAccount
                {
                    AccountEmail = request.AccountEmail,
                    AccountName = request.AccountName,
                    AccountPassword = _passwordHasher.HashPassword(request.AccountPassword),
                    AccountRole = 3
                };
                var result = await _accountRepository.Create(account);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
    }
}
