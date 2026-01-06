namespace SecondSmallest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 12, 5, 8, 20, 3 };// Sample array

            int smallest = arr[0];// Assume first element is the smallest
            int secondSmallest = int.MaxValue;//    Initialize second smallest to maximum possible value

            for (int i = 1; i < arr.Length; i++)// Start from the second element
            {
                if (arr[i] < smallest)//   Found new smallest element
                {
                    secondSmallest = smallest;// Update second smallest
                    smallest = arr[i];  // Update smallest
                }
                
                else if (arr[i] > smallest && arr[i] < secondSmallest)// Found new second smallest element
                {
                    secondSmallest = arr[i];// Update second smallest
                }
            }

            Console.WriteLine("Second smallest element: " + secondSmallest);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
