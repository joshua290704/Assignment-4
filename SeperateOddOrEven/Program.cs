namespace SeperateOddOrEven
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 2, 3, 4, 5, 6, 7, 8 };

            // Arrays to hold even and odd numbers
            int[] even = new int[array.Length];
            int[] odd = new int[array.Length];

            int evenCount = 0;
            int oddCount = 0;

            // Separate even and odd numbers
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 == 0)// Check for even number
                {
                    even[evenCount] = array[i];//   Store in even array
                    evenCount++;
                }
                else
                {
                    odd[oddCount] = array[i];//   Store in odd array
                    oddCount++;
                }
            }

            Console.WriteLine("\nEven numbers:");
            for (int i = 0; i < evenCount; i++)// Print even numbers
            {
                Console.Write(" "+even[i]);
            }

            Console.WriteLine("\nOdd numbers:");
            for (int i = 0; i < oddCount; i++)// Print odd numbers
            {
                Console.Write(" "+odd[i]);
            }

                Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
