namespace Application.Services
{
    public class RestaurantAddressService(IRestaurantAddressRepository restaurantAddressRepository,
        IRestaurantAddressMapper restaurantAddressMapper) : IRestaurantAddressService
    {
        public async Task<RestaurantAddressDTO> AddRestaurantAddressAsync(RestaurantAddressDTO restaurantAddressDTO)
        {
            var RestaurantAddress = restaurantAddressMapper.MapToModel(restaurantAddressDTO);
            await restaurantAddressRepository.CreateAsync(RestaurantAddress);
            return restaurantAddressMapper.MapToDTO(RestaurantAddress);
        }

        public async Task DeleteRestaurantAddressAsync(int id)
        {
            var restaurantAddress = await restaurantAddressRepository.GetByIdAsync(id) ?? throw new RestaurantAddressNotFoundException("RestaurantAddress doesnt exist!");

            await restaurantAddressRepository.DeleteAsync(restaurantAddress);
        }

        public async Task<IEnumerable<RestaurantAddressDTO>> GetAllRestaurantAdressesAsync()
        {
            var result = await restaurantAddressRepository.GetAllAsync();
            if (!result.Any())
                throw new RestaurantImageListEmptyException("List is empty!");
            return restaurantAddressMapper.MapToDTO(result);
        }

        public async Task<RestaurantAddressDTO> GetRestaurantAddressAsync(int id)
        {
            var restaurantAddress = await restaurantAddressRepository.GetByIdAsync(id) ?? throw new RestaurantAddressNotFoundException("RestaurantAddress doesnt exist!");
            return restaurantAddressMapper.MapToDTO(restaurantAddress);
        }

        public async Task UpdateRestaurantAddressAsync(RestaurantAddressDTO restaurantAddressDTO)
        {
            var restaurantAddress = await restaurantAddressRepository.GetByIdAsync(restaurantAddressDTO.Id) ?? throw new RestaurantAddressNotFoundException("RestaurantAddress doesnt exist!");
            await restaurantAddressRepository.UpdateAsync(restaurantAddress);
        }
    }
}
