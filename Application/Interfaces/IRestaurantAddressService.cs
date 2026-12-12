namespace Application.Interfaces
{
    public interface IRestaurantAddressService
    {
        public Task<RestaurantAddressDTO> AddRestaurantAddressAsync(RestaurantAddressDTO restaurantAddressDTO);
        public Task<IEnumerable<RestaurantAddressDTO>> GetAllRestaurantAdressesAsync();
        public Task<RestaurantAddressDTO> GetRestaurantAddressAsync(int id);
        public Task UpdateRestaurantAddressAsync(RestaurantAddressDTO restaurantAddressDTO);
        public Task DeleteRestaurantAddressAsync(int id);
    }
}
