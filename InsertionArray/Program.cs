namespace InsertionArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[10] { 10, 20, 30, 40, 50, 465, 500, 9, 8, 6 };
            int size = 5;   // current number of elements
            int newValue = 35;
            int position = size;

            // Find the position to insert
            for (int i = 0; i < size; i++)
            {
                if (newValue < arr[i])
                {
                    position = i;
                    break;
                }
            }

            // Shift elements to the right
            for (int i = size; i > position; i--)
            {
                arr[i] = arr[i - 1];
            }

            // Insert new value
            arr[position] = newValue;
            size++;

            Console.WriteLine("Array after inserting new value:");
            for (int i = 0; i < size; i++)
            {
                Console.Write(arr[i] + " ");
            }


            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
