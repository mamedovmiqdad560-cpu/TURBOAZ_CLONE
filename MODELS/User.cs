using System;
using System.Collections.Generic;
using System.Text;

namespace TURBOAZ.MODELS
{
    public class User
    {
        public string nickname;
        public string password;
       public bool IsAdmin = false;

        public User(string nickname, string password, bool IsAdmin = false) {
            this.nickname = nickname;
            this.password = password;
            this.IsAdmin = IsAdmin;

        
        }

    }

}
