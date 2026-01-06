namespace SquareMatrix
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the order of the square matrix: ");
            int n = int.Parse(Console.ReadLine());

            int[,] A = new int[n, n];
            int[,] B = new int[n, n];
            int[,] C = new int[n, n];

            // Input Matrix A
            Console.WriteLine("Enter elements of Matrix A:");
            for (int i = 0; i < n; i++)// Iterate through rows
            {
                for (int j = 0; j < n; j++)// Iterate through columns
                {
                    A[i, j] = int.Parse(Console.ReadLine());// Read each element
                }
            }

            // Input Matrix B
            Console.WriteLine("Enter elements of Matrix B:");//
            for (int i = 0; i < n; i++)// Iterate through rows
            {
                for (int j = 0; j < n; j++)// Iterate through columns
                {
                    B[i, j] = int.Parse(Console.ReadLine());// Read each element
                }
            }

            // Matrix Multiplication
            // C = A * B
            for (int i = 0; i < n; i++)
            {// Iterate through rows of A
                for (int j = 0; j < n; j++)
                {// Iterate through columns of B
                    C[i, j] = 0;
                    // Compute the dot product of row i of A and column j of B
                    for (int k = 0; k < n; k++)
                    // Iterate through columns of A / rows of B
                    {
                        C[i, j] += A[i, k] * B[k, j];// Multiply and accumulate
                    }
                }
            }

            // Display Result
            Console.WriteLine("Resultant Matrix:");
            for (int i = 0; i < n; i++)// Iterate through rows of C
            {
                for (int j = 0; j < n; j++)// Iterate through columns of C
                {
                    Console.Write(C[i, j] + "\t");// Print each element with tab spacing
                }
                Console.WriteLine();
            }
        
             
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
