namespace Application.Services
{
    public class RestaurantService(IRestaurantRepository restaurantRepository, IRestaurantMapper restaurantMapper) : IRestaurantService
    {
        public async Task<RestaurantDTO> AddRestaurantAsync(RestaurantDTO restaurantDTO)
        {
            var restaurant = restaurantMapper.MapToModel(restaurantDTO);
            restaurant = await restaurantRepository.CreateAsync(restaurant);
            return restaurantMapper.MapToDTO(restaurant);
        }

        public async Task DeleteRestaurantAsync(int id)
        {
           var restaurant = await restaurantRepository.GetByIdAsync(id) ?? throw new RestaurantNotFoundException("Restaurant doesnt exist!");

            await restaurantRepository.DeleteAsync(restaurant);
        }

        public async Task<IEnumerable<RestaurantDetailsDTO>> GetAllRestaurantAsync()
        {
            var result = await restaurantRepository.GetAllAsync();
            if (!result.Any())
                throw new RestaurantListEmptyException("List is empty!");
            return restaurantMapper.MapToResDTO(result);
        }

        public async Task<RestaurantDTO> GetRestaurantAsync(int id)
        {
            var restaurant = await restaurantRepository.GetByIdAsync(id) ?? throw new RestaurantAddressNotFoundException("Restaurant doesnt exist!");
            return restaurantMapper.MapToDTO(restaurant);
        }

        public async Task UpdateRestaurantAsync(RestaurantDTO restaurantDTO)
        {
            var restaurant = await restaurantRepository.GetByIdAsync(restaurantDTO.Id) ?? throw new RestaurantAddressNotFoundException("Restaurant doesnt exist!");

            await restaurantRepository.UpdateAsync(restaurant);
        }
    }
}
