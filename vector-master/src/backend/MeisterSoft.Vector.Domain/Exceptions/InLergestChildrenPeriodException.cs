namespace MeisterSoft.Vector.Domain.Exceptions
{
    public sealed class InLargestChildrenPeriodException : DomainValidationException
    {
        public string EntityName { get; }

        public string ChildrenCollectionEntityName { get; }

        public Period Period { get; }

        public Period LargestChildrenPeriod { get; }

        public InLargestChildrenPeriodException(
            string entityName,
            string childrenCollectionEntityName,
            Period period,
            Period largestChildrenPeriod)
        {
            EntityName = entityName;
            ChildrenCollectionEntityName = childrenCollectionEntityName;
            Period = period;
            LargestChildrenPeriod = largestChildrenPeriod;
        }

        public override object ToObject()
        {
            var obj = new
            {
                EntityName,
                ChildrenCollectionEntityName,
                Period,
                LargestChildrenPeriod
            };

            return obj;
        }
    }
}
