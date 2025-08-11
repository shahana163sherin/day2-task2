namespace day2_task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an odd number");
            int num = Convert.ToInt32(Console.ReadLine());
            int n = (num + 1) / 2;
            for(int i = 1; i <= n; i++)
            {
                for(int j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");

                }

                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");

                }

                Console.WriteLine();
  
            }
            for(int i = n - 1; i >= 1; i--)
            {
                for (int j = 1; j <= n - i; j++)
                {
                    Console.Write(" ");

                }

                for (int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");

                }

                Console.WriteLine();
            }
        }
    }
}
