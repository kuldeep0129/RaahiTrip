
namespace Application.Dtos.Geography
{
    public class DestinationDto
    {
        public int Id { get; set; }

        public int? CityId { get; set; }

        public string? CityName { get; set; }

        public int? ParentDestinationId { get; set; }

        public string? ParentDestinationName { get; set; }

        public string? DestinationName { get; set; }

        public bool IsActive { get; set; }
    }

    public class CreateDestinationDto
    {
        public int CityId { get; set; }
        public int? ParentDestinationId { get; set; }
        public string? DestinationName { get; set; }
    }

    public class UpdateDestinationDto : CreateDestinationDto
    {
        public int Id { get; set; }
    }

}
