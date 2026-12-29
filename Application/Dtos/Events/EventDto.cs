using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Events
{
    public class CreateEventDto
    {
        public string? EventName { get; set; }
        public string? EventCode { get; set; }
        public int DestinationId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateEventDto : CreateEventDto
    {
        public long Id { get; set; }
        public bool IsCancelled { get; set; }
    }

    public class EventDto : CreateEventDto
    {
        public long Id { get; set; }
        public string? DestinationName { get; set; }
        public string? EventStatus { get; set; }
        public bool IsActive { get; set; }
    }
}