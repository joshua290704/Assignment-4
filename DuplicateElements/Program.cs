namespace DuplicateElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 2, 3, 2, 2, 1, 5, 1 };
            int duplicateCount = 0;

            for (int i = 0; i < array.Length; i++)//outer loop
            {
                for (int j = i + 1; j < array.Length; j++)//inner loop
                {
                    if (array[i] == array[j])//check for duplicate
                    {
                        duplicateCount++;//increment count if duplicate found
                    }
                }
            }
            Console.WriteLine("Total number of duplicate elements: " + duplicateCount);

            Console.WriteLine("Press any key to exit...");  
            Console.ReadKey();
        }
    }
}
