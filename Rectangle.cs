using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assoop5
{
    internal class Rectangle : IRectangle
    {
        public double Width { get; private set; }
        public double Height { get; private set; }
        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area => Width * Height;

        double IShape.Area { get => Area; set => throw new NotImplementedException(); }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle:");
            Console.WriteLine($"  Width: {Width}");
            Console.WriteLine($"  Height: {Height}");
            Console.WriteLine($"  Area: {Area:F2}");
        }
    }
}
