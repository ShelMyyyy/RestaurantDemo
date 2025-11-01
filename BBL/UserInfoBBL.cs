using Common;
using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace BBL
{
    public class UserInfoBBL
    {
        //判断员工管理系统登录情况 0:密码错误，登录失败 1：登录成功 2：验证码错误
        public int judgeLogin(string userName, string psw)
        {
            //调用DAL
            UserInfoDAL userInfoDAL = new UserInfoDAL();
            //返回值有两种情况，null或者该用户对应的职位
            object v = userInfoDAL.selectLogin(userName, psw);
            if (v == null)//密码错误
            {
                return 0;
            }
            if (v.ToString() == "经理")
            {
                return 1;
            }
            return 2;
        }

        //判断餐厅管理系统登录情况
        public int RMSLogin(string userName, string psw,string inputcode)
        {
            string code = AuthCodeHelper.code;
            //调用DAL
            UserInfoDAL userInfoDAL = new UserInfoDAL();
            //返回值有两种情况，null或者该用户对应的职位
            object v = userInfoDAL.selectLogin(userName, psw);
            if (v == null)//密码错误
            {
                return 0;
            }
            else if(code!=inputcode)//验证码输入错误
            {
                return 2;
            }
            else
            {
                return 1;
            }
        }


        //调用DAL获取员工信息的视图
        public DataTable ShowAllUserInfo()
        {
            UserInfoDAL userinfoDAL = new UserInfoDAL();
            return userinfoDAL.SelectAllUserInfo();
        }

        //调用DAL修改数据
        public int UpdateSingleUserInfo(UpdatedUserInfoEntity updatedUserInfoEntity)
        {
            
            UserInfoDAL userinfoDAL = new UserInfoDAL();
           return userinfoDAL.UpdateUserInfo(updatedUserInfoEntity);
        }

        //调用DAL添加新员工
        public int InsertNewUser(NewUserInfoEntity newUserInfoEntity)
        {
            UserInfoDAL userinfoDal = new UserInfoDAL();
           return userinfoDal.InsertNewUser(newUserInfoEntity);

        }

        //调用DAL删除员工
        public int DeleteUser(int uid)
        {
            UserInfoDAL userInfoDAL =new UserInfoDAL();
           return userInfoDAL.DeleteUser(uid);
        }
       
       
    }
}
