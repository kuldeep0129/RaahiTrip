using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Property
{
    #region Property Contact
    public class CreatePropertyContactDto
    {
        public int PropertyId { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public PropertyContactType? ContactType { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class UpdatePropertyContactDto
    {
        public int Id { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public PropertyContactType? ContactType { get; set; }
        public bool? IsPrimary { get; set; }
    }

    public class PropertyContactDto
    {
        public int Id { get; set; }
        public int? PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ContactType { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime? UpdateAt { get; set; }
    }

    public class CustomerPropertyContactDto
    {
        public int Id { get; set; }
        public string? ContactName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? ContactType { get; set; }
        public bool IsPrimary { get; set; }
    }
    #endregion

 


}
