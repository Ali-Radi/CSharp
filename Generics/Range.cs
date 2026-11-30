using System;
using System.Numerics;

namespace Generics
{
    internal class Range<T> : IComparable<Range<T>> where T : IComparable<T>, INumber<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                throw new ArgumentException("Min cannot be greater than Max.");
            }
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public T Length()
        {
            return Max - Min;
        }

        public int CompareTo(Range<T>? other)
        {
            if (other is null) return 1;
            return this.Length().CompareTo(other.Length());
        }
    }
}
