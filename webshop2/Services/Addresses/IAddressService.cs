using webshop2.Models;

namespace webshop2.Services.Addresses
{
    public interface IAddressService
    {
        Task AddAddressAsync(Address address);
        Task DeleteAddressAsync(int addressId);
        List<Address> GetAddressesByAccountId(int accountId);
    }
}
