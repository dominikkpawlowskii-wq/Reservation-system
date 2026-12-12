namespace Application.Mappings
{
    public class RestaurantTableMapper : IRestaurantTableMapper
    {
        public RestaurantTableDTO MapToDTO(RestaurantTable restaurantTable)
        {
            return new RestaurantTableDTO(restaurantTable.Id, restaurantTable.NumberPlace, restaurantTable.RestaurantAddressId, restaurantTable.IsEnabled, restaurantTable.FeeForTable);
        }

        public IEnumerable<RestaurantTableDTO> MapToDTO(IEnumerable<RestaurantTable> restaurantTables)
        {
            ICollection<RestaurantTableDTO> restaurantTablesDTO = [];

            foreach(var restaurantTable in restaurantTables)
            {
                RestaurantTableDTO restaurantTableDTO = MapToDTO(restaurantTable);

                restaurantTablesDTO.Add(restaurantTableDTO);
            }

            return restaurantTablesDTO;
        }

        public RestaurantTable MapToModel(RestaurantTableDTO restaurantTableDTO)
        {
            return new RestaurantTable
            {
                Id = restaurantTableDTO.Id,
                FeeForTable = restaurantTableDTO.FeeForTable,
                IsEnabled = restaurantTableDTO.IsEnabled,
                NumberPlace = restaurantTableDTO.NumberPlace,
                RestaurantAddressId = restaurantTableDTO.RestaurantAddressId,
            };
        }
    }
}
