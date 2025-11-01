using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class UpdatedUserInfoEntity
    {
        private string _userName;
        private string _psw;
        private string _position;
        private string _realName;
        private string _uid;

       
        public string UserName { get; set; }
        public string Psw { get; set; }
        public string RealName { get; set; }
        public string Position { get; set; }
        public string Uid { get; set; }
        
        public UpdatedUserInfoEntity(string UserName,string Psw,string RealName,string Position,string Uid)
        {
            this.UserName = UserName;
            this.Psw = Psw;
            this.Position = Position;
            this.RealName = RealName;
            this.Uid = Uid;
        }
       
    }
}
