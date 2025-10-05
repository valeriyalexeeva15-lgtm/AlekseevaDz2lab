namespace AlekseevaDz2lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число: ");
            int number = int.Parse(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine($"число {number} чётное");
            }
            else
            {
                Console.WriteLine($"число {number} нечётное");
            }
        }
    }
 }

