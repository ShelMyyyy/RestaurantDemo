using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class NewUserInfoEntity
    {
        public string username { get; set; }
        public string password { get; set; }
        public string realname { get; set; }
        public string position { get; set; }

        public NewUserInfoEntity(string username, string password, string realname, string position)
        {
            this.username = username;
            this.password = password;
            this.realname = realname;
            this.position = position;
        }
    }
}
