namespace Matrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Define matrix dimension
            int rows = 2;
            int cols = 2;
            // Define two matrices
            int[,] mat1 = { { 1, 2 }, { 3, 4 } };
            int[,] mat2 = { { 5, 6 }, { 7, 8 } };
            int[,] sum = new int[rows, cols];

            // Matrix addition
            for (int i = 0; i < rows; i++)
            {// Iterate through rows
                for (int j = 0; j < cols; j++)
                {
                    sum[i, j] = mat1[i, j] + mat2[i, j];// Add corresponding elements
                }
            }

            Console.WriteLine("Sum of the matrices:");// Display the result
            for (int i = 0; i < rows; i++)// Iterate through rows
            {
                for (int j = 0; j < cols; j++)// Iterate through columns
                {
                    Console.Write(sum[i, j] + " ");// Print each element
                }
                Console.WriteLine();
            }
        
        
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }




    }
}
