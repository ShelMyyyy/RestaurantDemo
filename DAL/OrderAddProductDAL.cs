using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OrderAddProductDAL
    {
        //1.根据订单号和商品编号查询商品下单数量
        public object SelectProductCountDAL(int orderId,int proId)
        {
            string sql = "select count(*) from Order_Product where OrderId=@OrderId and ProId=@ProId;";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@OrderId",orderId),
                new SQLiteParameter("@ProId",proId),
            };

           return SQLHelper.GetExecuteScary(sql, sQLiteParameters);
        }

        //2.添加新下单商品
        public int InsertProductToOrderDAL(int orderId, int proId)
        {
            string sql = "INSERT INTO Order_Product (OrderId,ProId,ProCount,SubTime) " +
                "VALUES (@OrderId,@ProId,@ProCount,@SubTime);";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@OrderId",orderId),
                new SQLiteParameter("@ProId",proId),
                new SQLiteParameter("@ProCount",1),
                new SQLiteParameter("@SubTime",DateTime.Now)
            };
            return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //3.增加商品下单数量
        public int UpdateProductToOrderDAL(int orderId, int proId)
        {
            string sql = "UPDATE Order_Product SET ProCount = ProCount+1  WHERE OrderId =@OrderId AND ProId =@ProId;";
            SQLiteParameter[] sQLiteParameters =
           {
                new SQLiteParameter("@OrderId",orderId),
                new SQLiteParameter("@ProId",proId),
            };
            return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //4.查询订单下已下单商品信息
        public DataTable SelectProductInfoOrderedDAL(int orderId)
        {
            string sql = "select op.ProId,ProName,ProPrice,ProCount,ProUnit,(ProPrice*ProCount) totalPrice,CatName, op.SubTime " +
                "from CategoryInfo c,ProductInfo p,Order_Product op " +
                "where c.CatId=p.CatId and p.ProId=op.ProId and op.OrderId=@OrderId;";
            SQLiteParameter[] sQLiteParameter =
            {
                new SQLiteParameter("@OrderId",orderId)
            };
           return SQLHelper.GetFill(sql, sQLiteParameter);
        }

        //5.查询下单的商品数量和总价格
        public void SelectProductCountAndSumPriceDAL(int orderId,out int productCount,out int sumPrice)
        {
            string sql1 = "select sum(ProCount) from CategoryInfo c,ProductInfo p,Order_Product op " +
                "where c.CatId=p.CatId and p.ProId=op.ProId and op.OrderId=@OrderId;";
            string sql2 = "select sum(ProPrice*ProCount) from CategoryInfo c,ProductInfo p,Order_Product op " +
               "where c.CatId=p.CatId and p.ProId=op.ProId and op.OrderId=@OrderId;";

            productCount= int.Parse(SQLHelper.GetExecuteScary(sql1, new SQLiteParameter("@OrderId", orderId)).ToString());
            sumPrice= int.Parse(SQLHelper.GetExecuteScary(sql2, new SQLiteParameter("@OrderId", orderId)).ToString());
        }

        //6.根据座位id查询最新的订单号
        public object SelectOrderIdByDeskIdDAL(int deskId)
        {
            string sql = "select OrderId from Order_Desk where DeskId=@DeskId order by OrderId desc limit 0,1;";
           return SQLHelper.GetExecuteScary(sql, new SQLiteParameter("@DeskId", deskId));
        }
       
    }
}
