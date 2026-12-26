using Domain.Common.ConstrantEnums;
using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.User
{
    public class UserDetails : BaseDbModel
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; } 

        public string FirstName { get; set; } = default!;
        [AllowNull]
        public string? LastName { get; set; } 
        public string? DisplayName { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public Gender Gender { get; set; } = Gender.NotSpecified;
        public string? ProfileImageUrl { get; set; }
        public string PreferredLanguage { get; set; } = "en";
        public string? CountryCode { get; set; }
        public RegistrationProvider RegistrationSource { get; set; } = RegistrationProvider.Email;
        public DateTime? TermsAcceptedAtUtc { get; set; }
    }
}
