namespace assoop5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            IShape circle=new Circle(2.3);
            IShape rectangle = new Rectangle(2.2,1.3);
            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();
        }
    }
}
