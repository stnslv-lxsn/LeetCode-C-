
namespace Pizdec
{
    public class Solution
    {
        private int n;
        public int N { get => n; set => n = value >= 1 && value <= 5000 ? value : throw new Exception("Число вышло за границы."); }
        public int DieSimulator(int n, int[] rollMax)
        {
            N = n;
            int count = 0;
            int res = 0;
            int combins = rollMax.Length * rollMax.Length;
            foreach (int i in rollMax)
            {
                if (rollMax[i].Equals(rollMax[i + 1]) && !rollMax[i].Equals(rollMax[i + 2]))
                {
                    count++;
                }
                res = combins - count;
            }
            return res;
        }
        static void Main()
        {
            Solution solution = new Solution();

            int[] ints = { 1, 1, 2, 2, 2, 3 };

            int output = solution.DieSimulator(2, ints);

            Console.WriteLine(output);
        }
    }
}
