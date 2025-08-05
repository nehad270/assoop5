using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assoop5
{
    internal class Circle : ICircle
    {
        public double Radius { get;  set; }
        public double Area => Math.PI * Radius * Radius;

        double IShape.Area { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public Circle(double radius)
        { Radius = radius; }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle:");
            Console.WriteLine($"  Radius: {Radius}");
            Console.WriteLine($"  Area: {Area:F2}");
        }
    }
}
