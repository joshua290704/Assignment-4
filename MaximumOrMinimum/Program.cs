namespace MaximumOrMinimum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 10, 47, 55, 86 };

            int max = array[0];// Initialize max to the first element
            int min = array[0];// Initialize min to the first element

            for (int i = 1; i < array.Length; i++)// Start from the second element
            {
                if (array[i] > max)//   Compare for maximum
                {
                    max = array[i];// Update max if current element is greater
                }

                if (array[i] < min)//   Compare for minimum
                {
                    min = array[i];// Update min if current element is smaller
                }
            }

            Console.WriteLine("Maximum element: " + max);
            Console.WriteLine("Minimum element: " + min);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
