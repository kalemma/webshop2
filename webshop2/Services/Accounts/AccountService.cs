using webshop2.Data;
using webshop2.Models;
namespace webshop2.Services.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly MyDbContext _context;

        public AccountService(MyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new account to the database if the email is not already in use. Returns true if the account was added, false if an account with the same email already exists.
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task<bool> AddAccountAsync(Account account)
        {
            Account existingAccount = _context.Accounts.Where(a => a.Email == account.Email).FirstOrDefault();
            if (existingAccount == null)
            {
                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Creates a Guest account
        /// </summary>
        /// <param name="newAccount"></param>
        /// <returns></returns>
        public async Task CreateGuestAccount(Account newAccount)
        {
            if (newAccount != null)
            {
                _context.Accounts.Add(newAccount);
                _context.SaveChanges();
            }
        }
        /// <summary>
        /// Retrieves an account from the database by email. Returns the account if found, or null if no account with the given email exists.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public Account GetAccountByEmailAsync(string email)
        {
            return _context.Accounts.Where(a => a.Email == email).FirstOrDefault();
        }

        /// <summary>
        /// Checks if an account with the given email already exists in the database. Returns true if an account with the email exists, false otherwise.
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        public bool CheckAccountExist(string email)
        {
            if (_context.Accounts.Where(a => a.Email == email).FirstOrDefault() != null)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Checks if the provided email and password hash match an existing account in the database. Returns true if the credentials are valid, false otherwise.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="passwordHash"></param>
        /// <returns></returns>
        public bool CheckCredentials(string email, string passwordHash)
        {
            Account? account = _context.Accounts.Where(a => a.Email == email).FirstOrDefault();
            if (account != null && account.PasswordHash == passwordHash)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Deletes an account from the database by its ID. If no account with the given ID exists, the method does nothing.
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task DeleteAccountAsync(int accountId)
        {
            Account? account = _context.Accounts.Where(a => a.Id == accountId).FirstOrDefault();
            if (account != null)
            {
                _context.Accounts.Remove(account);
                await _context.SaveChangesAsync();
            }
        }
    }
}
