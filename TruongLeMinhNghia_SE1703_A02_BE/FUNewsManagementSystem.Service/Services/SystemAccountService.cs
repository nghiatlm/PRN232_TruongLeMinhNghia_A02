
using FUNewsManagementSystem.Common.Requests;
using FUNewsManagementSystem.Repository.Models;
using FUNewsManagementSystem.Repository.Repositories;

namespace FUNewsManagementSystem.Service.Services
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _repository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly INewsArticleRepository _newsArticleRepository;

        public SystemAccountService(ISystemAccountRepository repository, IPasswordHasher passwordHasher, INewsArticleRepository newsArticleRepository)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _newsArticleRepository = newsArticleRepository;
        }

        public async Task<bool> Create(AccountRequest request)
        {
            try
            {
                var account = new SystemAccount
                {
                    AccountEmail = request.AccountEmail,
                    AccountName = request.AccountName,
                    AccountPassword = _passwordHasher.HashPassword(request.AccountPassword),
                    AccountRole = request.AccountRole,
                };
                var result = await _repository.Create(account);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var accountExisting = await _repository.GetById(id);
                if (accountExisting == null) throw new Exception("Account do not exist");
                var checkCreatedArticles = await _newsArticleRepository.GetByCreatedById(id);
                if (checkCreatedArticles != null && checkCreatedArticles.Count > 0) throw new Exception("Cannot delete account with created articles.");
                var result = await _repository.Delete(accountExisting);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<List<SystemAccount>> GetAll()
        {
            try
            {
                var result = await _repository.GetSystemAccounts();
                return result ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<SystemAccount> GetByEmail(string email)
        {
            try
            {
                var result = await _repository.GetByEmail(email);
                return result ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<SystemAccount> GetById(int id)
        {
            try
            {
                var result = await _repository.GetById(id);
                return result ?? null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public async Task<bool> Update(int id, AccountUpdateRequest account)
        {
            try
            {
                var accountExisting = await _repository.GetById(id);
                if (accountExisting == null)
                {
                    throw new Exception("Account do not exist");
                }
                if (!string.IsNullOrEmpty(account.AccountEmail)) accountExisting.AccountEmail = account.AccountEmail;
                if (!string.IsNullOrEmpty(account.AccountName)) accountExisting.AccountName = account.AccountName;
                if (!string.IsNullOrEmpty(account.AccountPassword)) accountExisting.AccountPassword = account.AccountPassword;
                var result = await _repository.Update(accountExisting);
                return result == 1 ? true : false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
    }
}
