using webshop2.Data;
using webshop2.Models;

namespace webshop2.Services.Addresses
{
    public class AddressService : IAddressService
    {
        private readonly MyDbContext _context;
        public AddressService(MyDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new address to the database if the provided address object is not null. The method adds the address to the Addresses DbSet and saves the changes to the database asynchronously. If the address parameter is null, no action is taken.
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public async Task AddAddressAsync(Address address)
        {
            if (address != null)
            {
                await _context.Addresses.AddAsync(address);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Deletes an address from the database based on the provided address ID. The method first retrieves the address with the specified ID from the Addresses DbSet. If an address with the given ID exists, it is removed from the DbSet, and the changes are saved to the database asynchronously. If no address with the specified ID is found, no action is taken.
        /// </summary>
        /// <param name="addressId"></param>
        /// <returns></returns>
        public async Task DeleteAddressAsync(int addressId)
        {
            Address address = _context.Addresses.Where(a => a.Id == addressId).FirstOrDefault();
            if (address != null)
            {
                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Gets a list of addresses associated with a specific account ID. The method queries the Addresses DbSet to find all addresses where the AccountId matches the provided accountId parameter. The resulting list of addresses is returned to the caller. If no addresses are found for the given account ID, an empty list is returned.
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public List<Address> GetAddressesByAccountId(int accountId)
        {
            return _context.Addresses.Where(a => a.AccountId == accountId).ToList();
        }
    }
}
