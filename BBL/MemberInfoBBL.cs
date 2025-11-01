using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class MemberInfoBBL
    {
        //调用DAL查询当前页显示的数据
        public DataTable ShowCurrentPageMemberInfo(int currentPage, int eachPageCount)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            return memberInfoDAL.SelectMembercurrentPageInfo(currentPage, eachPageCount);
        }

        //调用DAL查询总会员数量
        public int GetMemberCount()
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            return Convert.ToInt32(memberInfoDAL.SelectAllMemberCount());
        }

        //调用DAL查询会员等级表
        public DataTable GetMemberType()
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            return memberInfoDAL.SelectMemberType();
        }

        //调用DAL根据选择的会员等级查询对应的折扣
        public object GetMemberDescription(int tid)
        {
            MemberInfoDAL memberinfoDAL = new MemberInfoDAL();
            return memberinfoDAL.SelectMemberDescription(tid);
        }

        //调用DAL增加会员
        public int AddMember(MemberInfo memberInfo)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            return memberInfoDAL.InsertMember(memberInfo);
        }

        //调用DAL修改会员信息
        public int UpdateMember(MemberInfo memberInfo)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
           return memberInfoDAL.UpdateMemberInfo(memberInfo);
        }

        //调用DAL删除会员
        public int DeleteMember(int mid)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
           return memberInfoDAL.DeleteMemberInfo(mid);
        }

        //调用DAL通过mid查询会员
        public DataTable QueryByMidBBL(int mid)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
           return memberInfoDAL.QueryByMidDAL(mid);
        }
        //调用DAL通过mname查询会员
        public DataTable QueryByMnameBBL(string mname)
        {
            MemberInfoDAL memberInfoDAL = new MemberInfoDAL();
            return memberInfoDAL.QueryByNameDAL(mname);
        }


    }
}
