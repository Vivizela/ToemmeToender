namespace ToemmeToender
{
    internal class Program
    {
        static double Volume(double radius, double height)
        {
            return 3.14 * Math.Pow(radius, 2) * height;

        }

        static double Area(double radius, double height)
        {
            return 2 * 3.14 * Math.Pow(radius, 2) + 2 * 3.14 * radius * height;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Volume(2, 5));
            Console.WriteLine(Area(2, 5));
        }
    }
}
