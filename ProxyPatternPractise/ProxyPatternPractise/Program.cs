using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProxyPatternPractise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IProtectedResource proxy = new ProtectedResourceProxy("Admin");
            proxy.AccessResource("Admin"); // Access granted

            IProtectedResource proxy2 = new ProtectedResourceProxy("User");
            proxy2.AccessResource("User"); // Access denied

            Console.ReadLine();
        }
    

    public interface IProtectedResource
    {
        void AccessResource(string userRole);
    }

    public class RealProtectedResource : IProtectedResource
    {
        private string _userRole;

        public RealProtectedResource(string userRole)
        {
            _userRole = userRole;
        }

        public void AccessResource(string userRole)
        {
            Console.WriteLine($"Accessing protected resource... Role: {_userRole}");
        }

        public void DisplayRole()
        {
            Console.WriteLine($"User role: {_userRole}");
        }
    }

    public class ProtectedResourceProxy : IProtectedResource
    {
        private RealProtectedResource _realResource;
        private string _userRole;

        public ProtectedResourceProxy(string userRole)
        {
            _userRole = userRole;
        }

        public void AccessResource(string userRole)
        {
            if (_userRole == "Admin")
            {
                // Lazy initialization (create real object only when needed)
                if (_realResource == null)
                    _realResource = new RealProtectedResource(_userRole);

                _realResource.AccessResource(userRole);
            }
            else
            {
                Console.WriteLine($"Access denied. Insufficient permissions. {_userRole}");
            }
        }
    }
}
}
