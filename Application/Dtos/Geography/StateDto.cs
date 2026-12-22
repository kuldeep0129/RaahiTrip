
namespace Application.Dtos.Geography
{
    public class StateDto
    {
        public int Id { get; set; }

        public string? StateCode { get; set; }

        public string? StateName { get; set; }

        public string? Description { get; set; }

        public int? CountryId { get; set; }

        public string? CountryName { get; set; }

        public bool IsActive { get; set; }
    }
}
