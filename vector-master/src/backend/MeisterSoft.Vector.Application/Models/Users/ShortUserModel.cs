using System;
using System.Linq;

namespace MeisterSoft.Vector.Application.Models.Users
{
    public class ShortUserModel
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string DisplayName { get; set; }

        public string Email { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }

        public string UserType { get; set; }

        public RoleModel[] Roles { get; set; } = new RoleModel[0];

        public Guid? ProviderId { get; set; }

        public string ProviderName { get; set; }

        public ShortUserModel()
        {

        }

        public ShortUserModel(AuthUserModel user)
        {
            Id = user.Id;
            UserName = user.UserName;
            DisplayName = user.DisplayName;
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
            MiddleName = user.MiddleName;
            UserType = user.UserType;
            Roles = user.Roles.ToArray();
            ProviderId = user.ProviderId;
        }
    }
}
