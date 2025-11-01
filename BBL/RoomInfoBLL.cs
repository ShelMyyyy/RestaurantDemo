using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class RoomInfoBLL
    {
        //调用DAL
        public DataTable SelectAllRoomInfoBLL()
        {
            RoomInfoDAL roomInfoDAL = new RoomInfoDAL();
          return roomInfoDAL.SelectAllRoomInfoDAL();
        }
    }
}
