
namespace Application.Dtos.Geography
{
    public class CountryDto
    {
        public int Id { get; set; }

        public string? CountryCode { get; set; }

        public string? CountryName { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
