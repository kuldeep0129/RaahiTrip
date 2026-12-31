namespace Application.Dtos.Events
{
    public class CreatePropertyEventMappingDto
    {
        public long PropertyId { get; set; }

        public long EventZoneId { get; set; }

        public decimal DistanceFromEvent { get; set; }

        public string? DistanceUnit { get; set; }
    }

    public class UpdatePropertyEventMappingDto
        : CreatePropertyEventMappingDto
    {
        public long Id { get; set; }
    }

    public class UpdateEventApprovalDto
    {
        public long Id { get; set; }

        public string? EventApprovalStatus { get; set; }
    }

    public class PropertyEventMappingDto
    {
        public long Id { get; set; }

        public long PropertyId { get; set; }

        public long EventZoneId { get; set; }

        public decimal DistanceFromEvent { get; set; }

        public string DistanceUnit { get; set; } = string.Empty;

        public string EventApprovalStatus { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}