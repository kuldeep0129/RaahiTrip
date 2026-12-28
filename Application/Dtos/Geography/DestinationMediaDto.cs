
namespace Application.Dtos.Geography
{
    public class DestinationMediaDto
    {
        public int Id { get; set; }

        public int? DestinationId { get; set; }

        public string? DestinationName { get; set; }

        public string? MediaType { get; set; }

        public string? FilePath { get; set; }

        public int? DisplayOrder { get; set; }

        public bool IsActive { get; set; }
    }

    public class UpdateDestinationMediaDto
    {
        public int Id { get; set; }
        public int? DisplayOrder { get; set; }
    }
}
