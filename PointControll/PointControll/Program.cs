namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Sisesta punktisumma: ");
            int sum = int.Parse(Console.ReadLine());

            if (sum >= 50)
            {
                Console.WriteLine("Tulemus : arvestatud");
            }
            else
            {
                Console.WriteLine("Tulemus : harjuta veel");
            }
        }
    }
}
