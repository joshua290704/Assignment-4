namespace DeleteElementinArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int size = 5;          // current number of elements
            int position = 2;      // position to delete (0-based index)

            // Check if position is valid
            if (position >= 0 && position < size)
            {
                // Shift elements to the left
                for (int i = position; i < size - 1; i++)
                {
                    arr[i] = arr[i + 1];
                }

                size--;

                Console.WriteLine("Array after deletion:");
                for (int i = 0; i < size; i++)
                {
                    Console.Write(arr[i] + " ");
                }
            }
            else
            {
                Console.WriteLine("Invalid position");
            }

            Console.WriteLine("Press any ke to exit");
            Console.ReadKey();
        }
    }
}
