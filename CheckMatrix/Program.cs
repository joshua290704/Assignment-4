namespace CheckMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of rows: ");
            int rows = int.Parse(Console.ReadLine());

            Console.Write("Enter number of columns: ");
            int cols = int.Parse(Console.ReadLine());

            int[,] A = new int[rows, cols];
            int[,] B = new int[rows, cols];

            // Input Matrix A
            Console.WriteLine("Enter elements of Matrix A:");
            for (int i = 0; i < rows; i++)// Iterate through rows
            {
                for (int j = 0; j < cols; j++)// Iterate through columns
                {
                    A[i, j] = int.Parse(Console.ReadLine());// Read each element
                }
            }

            // Input Matrix B
            Console.WriteLine("Enter elements of Matrix B:");
            for (int i = 0; i < rows; i++)// Iterate through rows
            {
                for (int j = 0; j < cols; j++)// Iterate through columns
                {
                    B[i, j] = int.Parse(Console.ReadLine());// Read each element
                }
            }

            // Check Equality
            bool equal = true;

            for (int i = 0; i < rows; i++)// Iterate through rows
            {
                for (int j = 0; j < cols; j++)//    Iterate through columns
                {
                    if (A[i, j] != B[i, j])// Compare corresponding elements
                    {
                        equal = false;// Set flag to false if any elements differ
                        break;
                    }
                }
                if (!equal)// If matrices are already found unequal, exit loop
                    break;
            }

            // Output Result
            if (equal)// If matrices are equal
                Console.WriteLine("The matrices are equal.");
            else// If matrices are not equal
                Console.WriteLine("The matrices are not equal.");


            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
