using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Q2
{
    internal class AuthenticationService : IAuthenticationService
    {
        public bool AuthenticateUser(string UserName, string Password)
        {
            if (UserName == "Mahmoud" && Password == "password123")
            {
                Console.WriteLine("User authenticated successfully.");
                return true;
            }
            else
            {
                Console.WriteLine("User is not authorized.");
                return false;
            }

        }

        public bool AuthorizeUser(string UserName, string role)
        {
            if (UserName == "Mahmoud" && role == "Administrator")
            {
                Console.WriteLine("User is authorized.");
                return true;
            }
            else if (UserName == "Mohamed" && role == "User")
            {
                Console.WriteLine("User is authorized.");
                return true;
            }
            else
            {
                Console.WriteLine("User is not authorized.");
                return false;
            }
        }
    }
}
