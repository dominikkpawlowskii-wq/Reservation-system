namespace Application.Interfaces
{
    public interface IRestaurantAddressMapper
    {
        public RestaurantAddress MapToModel(RestaurantAddressDTO restaurantAddressDTO);
        public RestaurantAddressDTO MapToDTO(RestaurantAddress restaurantAddress);
        public IEnumerable<RestaurantAddressDTO> MapToDTO(IEnumerable<RestaurantAddress> restaurantAddresses);
    }
}
