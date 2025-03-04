using System;
using System.Collections.Generic;
using System.Linq;

namespace MeisterSoft.Vector.Domain
{
    //todo: rename to PredefinedRoles and extract from Domain
    public static class VectorRole
    {
        public const string Economist = "economist";
        public const string Director = "director";
        public const string Teamleader = "teamleader";
        public const string ProjectManager = "projectManager";
        public const string User = "user";
        public const string Admin = "admin";
        public const string AccountManager = "accountManager";

        public static IEnumerable<string> AllRoles()
        {
            //todo: use reflection to all consts?
            return new List<string>
            {
                Economist,
                Director,
                Admin,
                ProjectManager,
                Teamleader,
                User,
                AccountManager
            };
        }

        public static bool IsDefined(string role)
        {
            return AllRoles().Contains(role);
        }

        public static bool IsPredefinedRole(string name)
        {
            return
               name == Economist ||
               name == Director ||
               name == Admin ||
               name == ProjectManager ||
               name == Teamleader ||
               name == User ||
               name == AccountManager;
        }
    }
}
