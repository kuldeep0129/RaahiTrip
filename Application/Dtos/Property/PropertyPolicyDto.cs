using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Property
{
    public class CreatePropertyPolicyDto
    {
        public int PropertyId { get; set; }
        public string? PolicyType { get; set; }
        public string? PolicyTitle { get; set; }
        public string? PolicyDescription { get; set; }
    }

    public class UpdatePropertyPolicyDto
    {
        public int Id { get; set; }
        public string? PolicyType { get; set; }
        public string? PolicyTitle { get; set; }
        public string? PolicyDescription { get; set; }
    }

    public class PropertyPolicyDto
    {
        public int Id { get; set; }
        public int? PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public string? PolicyType { get; set; }
        public string? PolicyTitle { get; set; }
        public string? PolicyDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
    }

    public class CustomerPropertyPolicyDto
    {
        public int Id { get; set; }
        public string? PolicyType { get; set; }
        public string? PolicyTitle { get; set; }
        public string? PolicyDescription { get; set; }
    }
}
