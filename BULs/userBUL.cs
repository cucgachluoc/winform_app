using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALs;
using DTOs;

namespace BULs
{
    public class userBUL
    {
        private userDAL userDAL = new userDAL();
        public userDTO Login(string username, string password)
        {
            return userDAL.GetUser(username, password);
        }

    }
}
