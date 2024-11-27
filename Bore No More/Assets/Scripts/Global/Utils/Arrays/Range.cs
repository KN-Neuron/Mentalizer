namespace Global.Utils.Arrays
{
    public class Range
    {
        public Range(int start, int end)
        {
            Start = start;
            End = end;
        }

        public int Start;
        public int End;

        public override string ToString()
        {
            return $"Range: ({Start}, {End})";
        }
    }
}