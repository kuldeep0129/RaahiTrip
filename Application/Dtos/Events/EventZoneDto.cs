using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Dtos.Events
{
    public class CreateEventZoneDto
    {
        public long EventId { get; set; }

        public string? ZoneName { get; set; }

        public string? ZoneCode { get; set; }

        public string? Description { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
    }

    public class UpdateEventZoneDto : CreateEventZoneDto
    {
        public long Id { get; set; }
    }

    public class EventZoneDto : CreateEventZoneDto
    {
        public long Id { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

