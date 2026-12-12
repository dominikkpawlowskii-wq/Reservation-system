namespace Application.Mappings
{
    public class RestaurantAddressMapper : IRestaurantAddressMapper
    {
        public RestaurantAddressDTO MapToDTO(RestaurantAddress restaurantAddress)
        {
            return new RestaurantAddressDTO(restaurantAddress.Id, restaurantAddress.Street ?? "", restaurantAddress.City ?? "", restaurantAddress.ApartmentNumber, restaurantAddress.DefaultTimeReservation, restaurantAddress.RestaurantId);
        }

        public IEnumerable<RestaurantAddressDTO> MapToDTO(IEnumerable<RestaurantAddress> restaurantAddresses)
        {
            ICollection<RestaurantAddressDTO> restaurantAddressesDTO = [];

            foreach (var restaurantAddress in restaurantAddresses)
            {
                RestaurantAddressDTO restaurantAddresDTO = MapToDTO(restaurantAddress);

                restaurantAddressesDTO.Add(restaurantAddresDTO);
            }

            return restaurantAddressesDTO;
        }

        public RestaurantAddress MapToModel(RestaurantAddressDTO restaurantAddressDTO)
        {
            return new RestaurantAddress
            {
                Id = restaurantAddressDTO.Id,
                DefaultTimeReservation = restaurantAddressDTO.DefaultTimeReservation,
                ApartmentNumber = restaurantAddressDTO.ApartmentNumber,
                City = restaurantAddressDTO.City,
                RestaurantId = restaurantAddressDTO.RestaurantId,
                Street = restaurantAddressDTO.Street,
            };
        }
    }
}
