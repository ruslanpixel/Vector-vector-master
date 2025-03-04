using MeisterSoft.Vector.Domain.Entities.Base;
using Newtonsoft.Json.Linq;
using System;

namespace MeisterSoft.Vector.Domain.Entities
{
    public sealed class UserSetting : Entity, IWithLastModified
    {
        public Guid UserId { get; set; }

        public string Key { get; set; }

        public JObject Data { get; set; }

        public DateTimeOffset LastModifiedDate { get; set; }
   
        public Guid LastModifiedById { get; set; }
    }
}
