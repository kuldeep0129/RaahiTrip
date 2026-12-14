using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common.Constants
{
    public static class AppRoles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string SupportExecutive = "SupportExecutive";
        public const string PropertyOwner = "PropertyOwner";
        public const string PropertyManager = "PropertyManager";
        public const string Receptionist = "Receptionist";
        public const string Housekeeping = "Housekeeping";
        public const string Customer = "Customer";

        public static readonly string[] All =
        {
            SuperAdmin, Admin, SupportExecutive, PropertyOwner,
            PropertyManager, Receptionist, Housekeeping, Customer
        };
    }
}
