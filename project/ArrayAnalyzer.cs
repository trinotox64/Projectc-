namespace SimpleApp
{
    public static class ArrayAnalyzer
    {
        public static (int negSum, int posCount) Analyze(int[] numbers)
        {
            int negSum = 0, posCount = 0;
            foreach (int num in numbers)
            {
                if (num < 0) negSum += num;
                else if (num > 0) posCount++;
            }
            return (negSum, posCount);
        }
    }
}