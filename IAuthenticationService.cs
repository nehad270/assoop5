using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assoop5
{
    internal interface IAuthenticationService
    {

      
       

        string AuthenticateUser();
        string AuthorizeUser(string role);

    }
}
