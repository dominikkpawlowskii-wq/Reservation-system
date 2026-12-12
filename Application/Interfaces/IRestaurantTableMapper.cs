namespace Application.Interfaces
{
    public interface IRestaurantTableMapper
    {
        public RestaurantTable MapToModel(RestaurantTableDTO restaurantTableDTO);
        public RestaurantTableDTO MapToDTO(RestaurantTable restaurantTable);
        public IEnumerable<RestaurantTableDTO> MapToDTO(IEnumerable<RestaurantTable> restaurantTables);
    }
}
