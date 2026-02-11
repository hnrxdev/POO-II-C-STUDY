namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("! ! ! ! ! !");

            int idade = 18;
            var idade2 = 19;

            if (idade2 >= 18)
            {
                Console.WriteLine("Pode entrar no buteco");
            }
            else
            {
                Console.WriteLine("Vai pra casa!");
            }

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{i}: Vou me dar bem em C#");
            }
        }
    }
}
