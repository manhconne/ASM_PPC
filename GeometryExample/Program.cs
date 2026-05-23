using System;
using System.Globalization;

namespace GeometryExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the dimenstions of the cylinder");
            
            Console.Write("Radius: ");
            double radius = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            
            Console.Write("Height: ");
            double height = double.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            
            Console.WriteLine();
            
            Cylinder cylinder = new Cylinder
            {
                Radius = radius,
                Height = height
            };
            
            cylinder.Process();
            
            Console.WriteLine("Cylinder Characteristics");
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "Radius: {0}, Height: {1}", cylinder.Radius, cylinder.Height));
            Console.WriteLine(cylinder.Result());
        }
    }
}
