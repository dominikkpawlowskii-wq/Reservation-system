namespace Application.Services
{
    public class RestaurantImageService(IRestaurantImageRepository restaurantImageRepository
        ,IRestaurantImageMapper restaurantImageMapper) : IRestaurantImageService
    {
        public async Task<RestaurantImageDTO> AddRestaurantImageAsync(RestaurantImageDTO restaurantImageDTO)
        {
            var restaurantImage = restaurantImageMapper.MapToModel(restaurantImageDTO);

            return restaurantImageMapper.MapToDTO(await restaurantImageRepository.CreateAsync(restaurantImage));
        }

        public async Task DeleteRestaurantImageAsync(int id)
        {
            var restaurantImage = await restaurantImageRepository.GetByIdAsync(id) ?? throw new RestaurantImageNotFoundException("RestaurantImage doesnt exist!");
            await restaurantImageRepository.DeleteAsync(restaurantImage);
        }

        public async Task<IEnumerable<RestaurantImageDTO>> GetAllRestaurantImagesAsync()
        {
            var result = await restaurantImageRepository.GetAllAsync();
            if (!result.Any())
                throw new RestaurantImageListEmptyException("List is empty!");
            return restaurantImageMapper.MapToDTO(result);
        }

        public async Task<RestaurantImageDTO> GetRestaurantImageAsync(int id)
        {
            var restaurantImage = await restaurantImageRepository.GetByIdAsync(id) ?? throw new RestaurantImageNotFoundException("RestaurantImage doesnt exist!");
            return restaurantImageMapper.MapToDTO(restaurantImage);
        }

        public async Task UpdateRestaurantImageAsync(RestaurantImageDTO restaurantImageDTO)
        {
            var restaurantImage = await restaurantImageRepository.GetByIdAsync(restaurantImageDTO.Id) ?? throw new RestaurantImageNotFoundException("RestaurantImage doesnt exist!");
            await restaurantImageRepository.UpdateAsync(restaurantImage);
        }
    }
}
