namespace assoop5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01:
            IShape circle = new Circle(2.3);
            IShape rectangle = new Rectangle(2.2, 1.3);
            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();
            #endregion


            IAuthenticationService authService = new BasicAuthenticationService(1234, "alice");

            string authResult = authService.AuthenticateUser();
            string authzResult = authService.AuthorizeUser("Admin");

            Console.WriteLine($"Authentication result: {authResult}");
            Console.WriteLine($"Authorization result for 'Admin': {authzResult}");

            Console.WriteLine();
            Console.WriteLine("Testing with incorrect credentials:");
            IAuthenticationService wrongAuth = new BasicAuthenticationService(9999, "bob");
            Console.WriteLine($"Authentication result: {wrongAuth.AuthenticateUser()}");
            Console.WriteLine($"Authorization result for 'Admin': {wrongAuth.AuthorizeUser("Admin")}");
        }
    }



}
    

