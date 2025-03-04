using MeisterSoft.Vector.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MeisterSoft.Vector.Application.Models
{
    [Obfuscation(Exclude = true)]
    public class TeamModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public TeamModel()
        {

        }

        public TeamModel(Team team)
        {
            Id = team.Id;
            Name = team.Name;
        }
    }
}
