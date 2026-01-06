namespace SortDecsending
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                //initialize array
                int[] array = { 5, 2, 9, 1, 7 };
                int temp;

                for (int i = 0; i < array.Length - 1; i++)//
                {
                    for (int j = i + 1; j < array.Length; j++)
                    {
                        if (array[i] < array[j])
                        {
                            temp = array[i];
                            array[i] = array[j];
                            array[j] = temp;
                        }
                    }
                }

                Console.WriteLine("Array sorted in descending order:");
                for (int i = 0; i < array.Length; i++)
                {
                    Console.Write(array[i] + " ");
                }

                Console.WriteLine("Press any key to exit");
                Console.ReadKey();
            }
        }
    }
}
