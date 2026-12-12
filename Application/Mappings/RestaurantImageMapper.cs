namespace Application.Mappings
{
    public class RestaurantImageMapper : IRestaurantImageMapper
    {
        public RestaurantImageDTO MapToDTO(RestaurantImage restaurantImage)
        {
            return new RestaurantImageDTO(restaurantImage.Id, restaurantImage.Image ?? "", restaurantImage.RestaurantId);
        }

        public IEnumerable<RestaurantImageDTO> MapToDTO(IEnumerable<RestaurantImage> restaurantImages)
        {
            ICollection<RestaurantImageDTO> restaurantImagesDTO = [];

            foreach (var image in restaurantImages)
            {
                RestaurantImageDTO restaurantImageDTO = MapToDTO(image);

                restaurantImagesDTO.Add(restaurantImageDTO);
            }
            return restaurantImagesDTO;
        }

        public RestaurantImage MapToModel(RestaurantImageDTO restaurantImageDTO)
        {
            return new RestaurantImage
            {
                Id = restaurantImageDTO.Id,
                Image = restaurantImageDTO.Image ?? "",
                RestaurantId = restaurantImageDTO.Id,
            };
        }
    }
}
