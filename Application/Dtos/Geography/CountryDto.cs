
using System.Text.Json.Serialization;

namespace Application.Dtos.Geography
{

    public class GetCountryDto
    {
        public int Id { get; set; }

        public string? CountryCode { get; set; }

        public string? CountryName { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }

    public class CountryDto
    {
        public int Id { get; set; }

        public string? CountryCode { get; set; }

        public string? CountryName { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }


    public class CreateCountryDto
    {
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Description { get; set; }

    }


    public class UpdateCountryDto
    {
        public int Id { get; set; }
        public string? CountryName { get; set; }
        public string? CountryCode { get; set; }

        public string? CurrencyCode { get; set; }

        public string? Description { get; set; }
    }
}
