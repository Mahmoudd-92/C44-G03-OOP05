using Assignment.Q1;
using Assignment.Q2;
using Assignment.Q3;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region MCQ
            /*Question 1:
               What is the primary purpose of an interface in C#?
               a) To provide a way to implement multiple inheritance    
               b) To define a blueprint for a class
               msh 3aref anhy fehom bas al documentaion be'ool B f insha'allah B

               Question 2:
               Which of the following is NOT a valid access modifier for interface members in C#?
               a) private

               Question 3:
               Can an interface contain fields in C#?
               b) No


               Question 4:
               In C#, can an interface inherit from another interface?
               b) Yes, interfaces can inherit from multiple interfaces

               Question 5:
               Which keyword is used to implement an interface in a class in C#?
               msh al mafrood (:)

               Question 6:
               Can an interface contain static methods in C#?
               b) Yes


               Question 7:
               In C#, can an interface have explicit access modifiers for its members?
               b) No, all members are implicitly public


               Question 8:
               What is the purpose of an explicit interface implementation in C#?
               a) To hide the interface members from outside access


               Question 9:
               In C#, can an interface have a constructor?
               b) No, interfaces cannot have constructors


               Question 10:
               How can a C# class implement multiple interfaces?
               c) By separating interface names with commas */
            #endregion

            #region Q1
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo
            //.Create two interfaces, ICircle and IRectangle, that inherit from IShape.Implement
            //these interfaces in classes Circle and Rectangle. Test your implementation by creating
            //instances of both classes and displaying their shape information.

            //Circle circle = new Circle(3);
            //circle.DisplayShapeInfo();
            //Rectangle rectangle = new Rectangle(7, 9);
            //rectangle.DisplayShapeInfo();

            #endregion

            #region Q2
            //Question 02:
            //  - In this example, we start by defining the IAuthenticationService interface with
            //    two methods: AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class
            //    implements this interface and provides the specific implementation for these methods.
            //  - In the BasicAuthenticationService class, the AuthenticateUser method compares the provided
            //    username and password with the stored credentials.It returns true if the user is
            //    authenticated and false otherwise.The AuthorizeUser method checks if the user with the
            //    given username has the specified role.It returns true if the user is authorized and false
            //    otherwise.
            //  - In the Main method, we create an instance of the BasicAuthenticationService class and
            //    assign it to the authService variable of type IAuthenticationService.We then call the
            //    AuthenticateUser and AuthorizeUser methods using this interface reference.
            //  - This implementation allows you to switch the authentication service implementation
            //    easily by creating a new class that implements the IAuthenticationService interface
            //    and providing the desired logic for authentication and authorization.

            //IAuthenticationService authService = new AuthenticationService();
            //authService.AuthenticateUser("mmm", "password123");
            //authService.AuthorizeUser("Mahmoud", "Administrator");
            #endregion

            #region Q3
            //Question 03:
            // - we define the INotificationService interface with a method SendNotification that takes a
            //   recipient and a message as parameters.
            // - We then create three classes: EmailNotificationService, SmsNotificationService, and
            //   PushNotificationService, which implement the INotificationService interface.
            // - In each implementation, we provide the logic to send notifications through the respective
            //   communication channel:
            // - The EmailNotificationService class simulates sending an email by outputting
            //   a message to the console.
            // - The SmsNotificationService class simulates sending an SMS by outputting
            //   a message to the console.
            // - The PushNotificationService class simulates sending a push notification by outputting
            //   a message to the console.
            // - In the Main method, we create instances of each notification service class and call the
            //   SendNotification method with sample recipient and message values.
            // - This implementation allows you to easily switch between different notification channels
            //   by creating new classes that implement the INotificationService interface and provide the
            //   specific logic for each channel.

            INotificationService emailService = new EmailNotificationService();
            emailService.SendNotification("Notfication#33", "Amr");
            Console.WriteLine("==========================");
            INotificationService smsService = new SmsNotificationService();
            smsService.SendNotification("Sms#66", "Aya");
            Console.WriteLine("==========================");
            INotificationService pushService = new PushNotificationService();
            pushService.SendNotification("push notification#55", "Gori");
            #endregion  
        }
    }
}
