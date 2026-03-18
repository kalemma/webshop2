using webshop2.Models;

namespace webshop2.Services.Accounts
{
    public interface IAccountService
    {
        Task<bool> AddAccountAsync(Account account);
        Task CreateGuestAccount(Account newAccount);
        Account GetAccountByEmailAsync(string email);
        bool CheckAccountExist(string email);
        bool CheckCredentials(string email, string passwordHash);
        Task DeleteAccountAsync(int accountId);
    }
}
