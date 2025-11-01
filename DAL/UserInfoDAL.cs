using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UserInfoDAL
    {

        //登录判断
        public object selectLogin(string userName,string psw)
        {
            //查询SQL语句
            string sql = "select position from userinfo where username=@username and password=@psw";
            SQLiteParameter[] sqliteParameters =
            {
                new SQLiteParameter("@username",userName),
                new SQLiteParameter("@psw",psw)
            };
            return SQLHelper.GetExecuteScary(sql, sqliteParameters);
        }

        //获取所有员工信息
        public DataTable SelectAllUserInfo()
        {
            string sql = "select * from userinfo";
          return SQLHelper.GetFill(sql);   
        }

        
        //修改员工信息
        public int UpdateUserInfo(UpdatedUserInfoEntity updatedUserInfoEntity)
        {
           /* Console.WriteLine("1=============================");
            Console.WriteLine(updatedUserInfoEntity.UserName);
            Console.WriteLine(updatedUserInfoEntity.Psw);
            Console.WriteLine(updatedUserInfoEntity.RealName);
            Console.WriteLine(updatedUserInfoEntity.Position);
            Console.WriteLine(updatedUserInfoEntity.Uid);*/
            string sql = "update userinfo set username=@username,password=@password,realname=@realname,position=@position where uid=@uid";
            SQLiteParameter[] sQLiteParameters = {
                new SQLiteParameter("@username",updatedUserInfoEntity.UserName),
                new SQLiteParameter("@password",updatedUserInfoEntity.Psw),
                new SQLiteParameter("@realname",updatedUserInfoEntity.RealName),
                new SQLiteParameter("@position",updatedUserInfoEntity.Position),
                new SQLiteParameter("@uid",updatedUserInfoEntity.Uid),
            };
           return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }


        //添加新员工
        public int InsertNewUser(NewUserInfoEntity newUserInfoEntity)
        {
            string sql = "insert into UserInfo (username,password,realname,position) " +
                "values (@username,@password,@realname,@position)";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@username",newUserInfoEntity.username),
                new SQLiteParameter("@password",newUserInfoEntity.password),
                new SQLiteParameter("@realname",newUserInfoEntity.realname),
                new SQLiteParameter("@position",newUserInfoEntity.position),

            };
           return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //删除员工
        public int DeleteUser(int uid)
        {
            string sql = "delete from UserInfo where uid=@uid";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@uid", uid);
           return  SQLHelper.GetExecuteNonQuery(sql, sQLiteParameter);
        }
    }
}
