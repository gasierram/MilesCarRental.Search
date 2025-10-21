using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{
    public class DateRange
    {
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public DateRange(DateTime start, DateTime end)
        {
            if (end < start)
            {
                throw new ArgumentException("End date must be greater than or equal to start date.");
            }
            Start = start;
            End = end;
        }
        private DateRange() { }

        public bool Contains(DateTime date)
        {
            return date >= Start && date <= End;
        }
    }
}
