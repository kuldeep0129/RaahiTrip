using Domain.Entity.Common;
using Domain.Entity.Idnetity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity.Model.Vendor
{
    public class VendorBankAccounts : BaseDbModel
    {
        [Key]
        public int Id { get; set; }
        public string? UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public ApplicationUser? user { get; set; }
        public string? AccountHolderName { get; set; }
        public string? AccountNumberEncrypted { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankName { get; set; }
        public bool? IsPrimaryBankName { get; set; }
        public bool? IsVerified { get; set; }
    }
}
