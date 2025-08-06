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

            #region Question 02:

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




            #endregion
            #region Question 03:

            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("alice@example.com", "Welcome to our platform!");
            smsService.SendNotification("+1234567890", "Your verification code is 1234.");
            pushService.SendNotification("user123", "You have a new message.");
        





        #endregion




    }
    }
}
        


