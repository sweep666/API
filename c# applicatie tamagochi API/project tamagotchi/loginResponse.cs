using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class loginResponse
    {
        public bool success { get; set; }
        public string session_key { get; set; }
        public int user_id { get; set; }
    }
}
