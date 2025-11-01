using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class MemberInfo
    {
        public int Mid { get; set; } //会员编号
        public string Mname { get; set; } //会员姓名
        public string Gender { get; set; }//会员性别
        public int Type { get; set; } //会员类型
        public double Discount { get; set; } //会员折扣
        public double Money { get; set; } //会员余额
        public int Points { get; set; } //会员积分
        public DateTime Birthday { get; set; } //会员生日
        public string PhoneNum { get; set; } //会员电话号码
        public DateTime RegistDate { get; set; } //会员注册日期
        public DateTime EndDate { get; set; } //会员结束日期
        public int RemoveFlag { get; set; } //会员是否被删除

        public MemberInfo()
        {
        }

        public MemberInfo(string mname, string gender, int type, double discount, double money, int points, DateTime birthday, string phoneNum, DateTime registDate, DateTime endDate)
        {
            Mname = mname;
            Gender = gender;
            Type = type;
            Discount = discount;
            Money = money;
            Points = points;
            Birthday = birthday;
            PhoneNum = phoneNum;
            RegistDate = registDate;
            EndDate = endDate;
        }

        public MemberInfo(int mid, string mname, string gender, int type, double discount, double money, int points, DateTime birthday, string phoneNum, DateTime registDate, DateTime endDate)
        {
            Mid = mid;
            Mname = mname;
            Gender = gender;
            Type = type;
            Discount = discount;
            Money = money;
            Points = points;
            Birthday = birthday;
            PhoneNum = phoneNum;
            RegistDate = registDate;
            EndDate = endDate;
        }
    }
}
