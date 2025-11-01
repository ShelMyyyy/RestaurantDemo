using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class RoomInfoDAL
    {
        //查询所有未被隐藏的房间
        public DataTable SelectAllRoomInfoDAL()
        {
            string sql = "select RoomId,RoomName,RoomMinConsumption,DelFlag,SubTime from RoomInfo where DelFlag=0;";
            return SQLHelper.GetFill(sql);
        }
    }
}
