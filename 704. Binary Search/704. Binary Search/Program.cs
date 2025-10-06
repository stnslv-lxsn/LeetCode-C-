namespace BS
{
    public class Binary
    {
        public int Search(int[] nums, int target)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (target.Equals(nums[i]))
                {
                    count = i;
                    break;
                }
                else count = -1;
            }
            return count;
        }
        static void Main()
        {
            var B = new Binary();

            int[] nums = { -1, 0, 3, 5, 9, 12 };

            Console.WriteLine(B.Search(nums, 12));

            Console.WriteLine(Array.BinarySearch(nums, 12));
        }
    }
}