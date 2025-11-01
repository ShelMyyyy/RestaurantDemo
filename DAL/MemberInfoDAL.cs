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
    public class MemberInfoDAL
    {

        //根据当前的页数currentPage显示相应的数据
        public DataTable SelectMembercurrentPageInfo(int currentPage, int eachPageCount)
        {
            string sql = "select * from MemberInfo where removeFlag=0 limit (@currentPage-1)*@eachPageCount,@eachPageCount ;";
            //SQLiteParameter sQLiteParameter = new SQLiteParameter("@currentPage", currentPage);
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@currentPage", currentPage),
                new SQLiteParameter("@eachPageCount",eachPageCount)
            };

            return SQLHelper.GetFill(sql, sQLiteParameters);
        }


        //查询会员的总条数
        public object SelectAllMemberCount()
        {
            string sql = "select count(mid) from MemberInfo where removeFlag=0;";
            return SQLHelper.GetExecuteScary(sql);

        }

        //增加会员
        public int InsertMember(MemberInfo memberInfo)
        {
            string sql = "INSERT INTO MemberInfo (mname,gender,type,discount,money,points,birthday,phoneNum,registDate,endDate) " +
                "VALUES (@mname,@gender,@type,@discount,@money,@points,@birthday,@phoneNum,@registDate,@endDate);";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@mname",memberInfo.Mname),new SQLiteParameter("@gender",memberInfo.Gender),
                new SQLiteParameter("@type",memberInfo.Type),new SQLiteParameter("@discount",memberInfo.Discount),
                new SQLiteParameter("@money",memberInfo.Money),new SQLiteParameter("@points",memberInfo.Points),
                new SQLiteParameter("@birthday",memberInfo.Birthday),new SQLiteParameter("@phoneNum",memberInfo.PhoneNum),
                new SQLiteParameter("@registDate",memberInfo.RegistDate),new SQLiteParameter("@endDate",memberInfo.EndDate),
            };
            return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //查询会员等级表
        public DataTable SelectMemberType()
        {
            string sql = "select * from MemberType;";
            return SQLHelper.GetFill(sql);
        }
        //根据选择的会员等级查询对应的折扣
        public object SelectMemberDescription(int tid)
        {
            string sql = "select description from MemberType where tid=@tid;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@tid", tid);
            return SQLHelper.GetExecuteScary(sql, sQLiteParameter);
        }

        //修改会员信息
        public int UpdateMemberInfo(MemberInfo memberInfo)
        {
            string sql = "UPDATE MemberInfo SET mname =@mname,gender =@gender,type =@type," +
                "discount =@discount,money =@money,points =@points,birthday =@birthday," +
                "phoneNum =@phoneNum,registDate =@registDate,endDate =@endDate WHERE mid =@mid ;";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@mname",memberInfo.Mname),new SQLiteParameter("@gender",memberInfo.Gender),
                new SQLiteParameter("@type",memberInfo.Type), new SQLiteParameter("@discount",memberInfo.Discount),
                new SQLiteParameter("@money",memberInfo.Money),new SQLiteParameter("@points",memberInfo.Points),
                new SQLiteParameter("@birthday",memberInfo.Birthday),new SQLiteParameter("@phoneNum",memberInfo.PhoneNum),
                new SQLiteParameter("@registDate",memberInfo.RegistDate),new SQLiteParameter("@endDate",memberInfo.EndDate),
                new SQLiteParameter("@mid",memberInfo.Mid),
            };

          return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //删除会员(逻辑上删除，更改对应的标识，实际仍然在数据库中)
        public int DeleteMemberInfo(int mid)
        {
            string sql = "update MemberInfo set removeFlag=1 where mid=@mid";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@mid",mid);
            return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameter);
        }

        //根据输入mid查询对应的会员信息
        public DataTable QueryByMidDAL(int mid)
        {
            string sql = "select * from MemberInfo where removeFlag=0 and mid=@mid";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@mid", mid);
           return SQLHelper.GetFill(sql, sQLiteParameter);
        }
        //根据姓名查询会员信息
        public DataTable QueryByNameDAL(string mname)
        {
            string sql = "select * from MemberInfo where removeFlag=0 and mname like @mname;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@mname","%"+mname+ "%");
            return SQLHelper.GetFill(sql, sQLiteParameter);
        }


    }
}
