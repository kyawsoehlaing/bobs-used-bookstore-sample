using System;

namespace Bookstore.Web.Startup
{
    public class DbSecrets
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
