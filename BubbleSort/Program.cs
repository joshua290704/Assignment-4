namespace BubbleSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of elements: ");
            int n = int.Parse(Console.ReadLine());

            int[] arr = new int[n];

            Console.WriteLine("Enter the elements:");
            for (int i = 0; i < n; i++)// Input elements
            {
                arr[i] = int.Parse(Console.ReadLine());
            }

            // Bubble Sort Logic
            for (int i = 0; i < n - 1; i++)//outer loop
            {
                for (int j = 0; j < n - i - 1; j++)//inner loop
                {
                    if (arr[j] > arr[j + 1])//compare adjacent elements
                    {
                        int temp = arr[j];//swap if out of order
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }

            // Display Sorted Array
            Console.WriteLine("Sorted array:");
            for (int i = 0; i < n; i++)// Output elements
            {
                Console.Write(arr[i] + " ");// Print each element
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
