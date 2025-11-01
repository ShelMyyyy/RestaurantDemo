using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DeskInfoDAL
    {
        //根据房间id查询改房间下的所有桌子
        public DataTable SelectDeskInfoByRoomIdDAL(int roomId)
        {
            string sql = "select DeskId,DeskName,DeskRemark,DeskState,DelFlag,SubTime from DeskInfo where RoomId=@RoomId and DelFlag=0;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@RoomId", roomId);
           return SQLHelper.GetFill(sql, sQLiteParameter);
        }

    }
}
