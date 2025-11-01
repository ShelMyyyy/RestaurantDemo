using Entity;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AddOrderDAL
    {

        //插入新订单
        public object InsertOrderDAL(AddOrderInfoDTO addOrderInfoDTO)
        {
            string sql = "INSERT INTO OrderInfo (SubTime,Remark,NumberOfDiners) VALUES (@SubTime,@Remark,@NumberOfDiners);" +
                "select last_insert_rowid();";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@SubTime",addOrderInfoDTO.SubTime),
                new SQLiteParameter("@Remark",addOrderInfoDTO.Remark),
                new SQLiteParameter("@NumberOfDiners",addOrderInfoDTO.NumberOfDiners)
            };
           return SQLHelper.GetExecuteScary(sql, sQLiteParameters);//返回最新的主键值,即最新的订单号
        }

        //添加订单和桌子关系表信息
        public int InsertOrderId_DeskIdDAL(int orderId,int deskId)
        {
            string sql = "INSERT INTO Order_Desk (OrderId,DeskId) VALUES (@OrderId,@DeskId);";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@OrderId",orderId),
                new SQLiteParameter("@DeskId",deskId)
            };
          return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //更改下单座位的状态
        public int UpdateDestStateDAL(int deskId)
        {
            string sql = "update DeskInfo set DeskState=1 where DeskId=@DeskId;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@DeskId", deskId);
           return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameter);
        }
    }
}
