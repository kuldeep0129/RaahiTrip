using Domain.Common.ConstrantEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dtos.Profile
{

    public class GetVendorApproveDocumentDto
    {
        public int Id { get; set; }
        public string? VendorName { get; set; }
        public string? Email { get; set; }
        public string? DocumentType { get; set; }
        public string? DocumentImage { get; set; }
        public DateTime? CreateAt { get; set; }
    }

    public class VendorDocumentApprovalDto
    {
        public int Id { get; set; }
        public ApprovalStatusType Status { get; set; }
    }
}
