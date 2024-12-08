using System;
using System.Collections.Generic;
using System.Linq;

namespace Global.Utils.Arrays
{
    
    public static class ArrayRangeCopier<T>
    {
        public static T[] CopyRanges(T[] source, Range[] ranges, int targetCount)
        {
            var target = new T[targetCount];
            var idx = 0;
            int length;
            foreach (var range in ranges)
            {
                length = range.End - range.Start + 1;
                Array.Copy(source, range.Start, target, idx, range.End - range.Start + 1);
                idx += length;
            }
            return target;
        }


        public static Range[] CalculateRanges(int[] selectedIds)
        {
            if (selectedIds.Length == 0)
                throw new ArgumentException("ArrayRangeCopier: SelectedIds array is empty");

            Array.Sort(selectedIds);
            
            var ranges = new List<Range>();
            ranges.Add(new(selectedIds[0], selectedIds[0]));
            
            for (int i = 1; i < selectedIds.Length; i++)
            {
                if (selectedIds[i] == ranges.Last().End + 1)
                    ranges.Last().End += 1;
                else
                    ranges.Add(new Range(selectedIds[i], selectedIds[i]));
            }
            return ranges.ToArray();
        }
    }
}