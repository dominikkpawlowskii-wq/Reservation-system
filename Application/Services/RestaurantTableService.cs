namespace Application.Services
{
    public class RestaurantTableService(IRestaurantTableRepository restaurantTableRepository
        ,IRestaurantTableMapper restaurantTableMapper) : IRestaurantTableService
    {
        public async Task<RestaurantTableDTO> AddRestaurantTableAsync(RestaurantTableDTO restaurantTableDTO)
        {
            var restaurantTable = restaurantTableMapper.MapToModel(restaurantTableDTO);

            return restaurantTableMapper.MapToDTO(await restaurantTableRepository.CreateAsync(restaurantTable) ?? new RestaurantTable());
        }

        public async Task DeleteRestaurantTableAsync(int id)
        {
            var restaurantTable = await restaurantTableRepository.GetByIdAsync(id) ?? throw new RestaurantTableNotFoundException("RestaurantTable doesnt exist!");

            await restaurantTableRepository.DeleteAsync(restaurantTable);
        }

        public async Task<IEnumerable<RestaurantTableDTO>> GetAllRestaurantsTableAsync()
        {
            var result = await restaurantTableRepository.GetAllAsync();
            if (!result.Any())
                throw new RestaurantTableListEmptyException("List is empty!");
            return restaurantTableMapper.MapToDTO(result);
        }

        public async Task<RestaurantTableDTO> GetRestaurantTableAsync(int id)
        {
            var restaurantTable = await restaurantTableRepository.GetByIdAsync(id) ?? throw new RestaurantTableNotFoundException("RestaurantTable doesnt exist!");
            return restaurantTableMapper.MapToDTO(restaurantTable);
        }

        public async Task<RestaurantTableDTO> GetRestaurantTableAsync(int numberPlace, int id)
        {
            var result = await restaurantTableRepository.GetByIdAsync(numberPlace, id) ?? throw new RestaurantTableNotFoundException("RestaurantTable doesnt exist!");

            return restaurantTableMapper.MapToDTO(result);
        }

        public async Task UpdateRestaurantTableAsync(RestaurantTableDTO restaurantTableDTO)
        {
            var restaurantTable = await restaurantTableRepository.GetByIdAsync(restaurantTableDTO.Id) ?? throw new RestaurantTableNotFoundException("RestaurantTable doesnt exist!");
            await restaurantTableRepository.UpdateAsync(restaurantTableMapper.MapToModel(restaurantTableDTO));
        }
    }
}
