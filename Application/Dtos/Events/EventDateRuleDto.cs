namespace Application.Dtos.Events
{
    public class CreateEventDateRuleDto
    {
        public long EventId { get; set; }

        public string RuleName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string RuleType { get; set; } = string.Empty;

        // JSON string
        public string RuleValue { get; set; } = "{}";

        public int Priority { get; set; }
    }

    public class UpdateEventDateRuleDto : CreateEventDateRuleDto
    {
        public long Id { get; set; }
    }

    public class EventDateRuleDto : CreateEventDateRuleDto
    {
        public long Id { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}