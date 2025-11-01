using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class OrderPayBLL
    {
        //1.调用DAL查询根据尾号查询会员信息
        public DataTable SelectMemberInfoByPhoneNum(string phoneNum)
        {
            OrderPayDAL orderPayDAL = new OrderPayDAL();
            return orderPayDAL.SelectMemberInfoByPhoneNum(phoneNum);
        }
    }
}
