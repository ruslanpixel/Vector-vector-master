using System;

namespace MeisterSoft.Vector.Application.Exceptions
{
    public class ImageNotSetException<TEntity> : Exception
    {
        public static readonly string pattern = "Image not set for {0} with Id='{1}'";

        public Guid ProjectId { get; }

        public ImageNotSetException(Guid entityId) : base(string.Format(pattern, typeof(TEntity).Name,entityId))
        {
            ProjectId = entityId;
        }
    }
}
