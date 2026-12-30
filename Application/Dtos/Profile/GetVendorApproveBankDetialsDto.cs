using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Profile
{
    public class GetVendorApproveBankDetialsDto
    {
        public int Id { get; set; }
        public string? VendorName { get; set; }
        public string? Email { get; set; }
        public string? BankName { get; set; }
        public string? BankNumber { get; set; }
        public string? BankHolderName { get; set; }
        public string? IFSCCode { get; set; }
        public DateTime? CreateAt { get; set; }
    }

    public class VendorBankDetailsApprovalDto
    {
        public int Id { get; set; }
        public bool Status { get; set; }
    }
}
