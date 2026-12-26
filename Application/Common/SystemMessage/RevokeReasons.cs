using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.SystemMessage
{
    public static class RevokeReasons
    {
        public const string Rotated = "Rotated";
        public const string ReuseDetected = "ReuseDetected";
        public const string LoggedOut = "LoggedOut";
        public const string LoggedOutAll = "LoggedOutAll";
        public const string UserDisabled = "UserDisabled";
        public const string PasswordChanged = "PasswordChanged";   // user changed password while logged in
        public const string PasswordReset = "PasswordReset";       // user reset password via forgot-password
    }
}
