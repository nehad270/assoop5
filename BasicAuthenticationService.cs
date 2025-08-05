using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assoop5
{
    internal class BasicAuthenticationService : IAuthenticationService,IComparable
    {
        public int password { get; set; }
        public string username { get; set; }

        public BasicAuthenticationService( int Password ,string Name )
        {
            password = Password;
            username = Name;
    
        }
            private Dictionary<string, (int Password, string Roles)> users =
          new Dictionary<string, (int, string)>
      {
            { "alice", (1234, "Admin,User") },
            { "bob", (5678, "User") }
      };
        public string  AuthenticateUser()
        {
            if (users.ContainsKey(username) && users[username].Password == password)
            {
                return "Success";
            }
            return "Failure";
        }

        public string  AuthorizeUser(string role)
        {
            if (users.ContainsKey(username))
            {
                string[] roles = users[username].Roles.Split(',');
                foreach (string r in roles)
                {
                    if (r.Trim() == role)
                    {
                        return "Authorized";
                    }
                }
            }
            return "Unauthorized";
        }

        public int CompareTo(object? obj)
        {
            throw new NotImplementedException();
        }
    }
}
