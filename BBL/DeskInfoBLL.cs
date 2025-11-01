using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public  class DeskInfoBLL
    {
        //调用DAL根据Roomid查询桌子信息
        public DataTable SelectDeskInfoByRoomIdBLL(int roomId)
        {
            DeskInfoDAL deskInfoDAL = new DeskInfoDAL();
            return deskInfoDAL.SelectDeskInfoByRoomIdDAL(roomId);
        }
    }
}
