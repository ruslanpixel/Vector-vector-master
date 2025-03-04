using MeisterSoft.Vector.Domain.Exceptions;
using System;

namespace MeisterSoft.Vector.Domain
{
    public class Period : IEquatable<Period>
    {
        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        // Намеренно используется инициализаторы, т.к. при получении Period из БД не нужна валидация       
        public Period()
        {

        }

        public Period(DateTime start, DateTime end)
        {
            if (start > end)
                throw new BadRequestException($"{nameof(Start)} is greater than {nameof(End)}");

            Start = start;
            End = end;
        }

        public bool OutOfRange(Period period)
        {
            if (period == null)
                throw new ArgumentNullException(nameof(period));

            // Тут намеренно сравниваются только даты
            return Start.Date < period.Start.Date || End.Date > period.End.Date;
        }

        public bool InRange(Period period)
        {
            if (period == null)
                throw new ArgumentNullException(nameof(period));

            // Тут намеренно сравниваются только даты
            return Start.Date > period.Start.Date || End.Date < period.End.Date;
        }

        public bool Equals(Period other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return Start == other.Start && End == other.End;
        }
    }
}
