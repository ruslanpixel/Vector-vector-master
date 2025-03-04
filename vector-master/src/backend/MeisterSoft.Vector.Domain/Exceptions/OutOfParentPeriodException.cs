namespace MeisterSoft.Vector.Domain.Exceptions
{
    public sealed class OutOfParentPeriodException : DomainValidationException
    {
        public string EntityName { get; }

        public string ParentEntityName { get; }

        public Period Period { get; }

        public Period ParentPeriod { get; }

        public OutOfParentPeriodException(
            string entityName,
            string parentEntityName,
            Period period,
            Period parentPeriod)
        {
            EntityName = entityName;
            ParentEntityName = parentEntityName;
            Period = period;
            ParentPeriod = parentPeriod;
        }

        public override object ToObject()
        {
            return new
            {
                EntityName,
                ParentEntityName,
                Period,
                ParentPeriod
            };
        }
    }
}
