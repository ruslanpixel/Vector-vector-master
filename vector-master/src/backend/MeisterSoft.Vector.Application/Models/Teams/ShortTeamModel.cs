using System;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models.Teams
{
    [Obfuscation(Exclude = true)]
    public class ShortTeamModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int UsersCount { get; set; }
    }
}
