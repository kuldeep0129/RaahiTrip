
namespace Application.Dtos.Geography
{
    public class CityDto
    {
        public int Id { get; set; }

        public string? CityCode { get; set; }

        public string? CityName { get; set; }

        public string? Pincode { get; set; }

        public string? Description { get; set; }

        public int? StateId { get; set; }

        public string? StateName { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public bool IsActive { get; set; }
    }

    public class CreateCityDto
    {
        public string? CityCode { get; set; }
        public string? CityName { get; set; }
        public string? Pincode { get; set; }
        public string? Description { get; set; }
        public int StateId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }

    public class UpdateCityDto : CreateCityDto
    {
        public int Id { get; set; }
    }
}
