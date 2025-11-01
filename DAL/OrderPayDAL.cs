using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class OrderPayDAL
    {
        //1.根据会员尾号查询会员信息
        public DataTable SelectMemberInfoByPhoneNum(string phoneNum)
        {
            string sql = "select * from MemberInfo where phoneNum like @phoneNum;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@phoneNum", "_______" + phoneNum);
            return  SQLHelper.GetFill(sql, sQLiteParameter);
        }
    }
}
