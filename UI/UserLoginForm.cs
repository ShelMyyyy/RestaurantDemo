using BBL;
using Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class UserLoginForm : Form
    {
        public UserLoginForm()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            //1.获取登录信息
            string userName = userNameBox.Text;
            string psw = pswBox.Text;
           string realpasswrd= MD5Helper.Compute(psw);

            //2.判断登录情况  0:密码错误，登录失败 1：登录成功 2：登录成功，但不是经理的账户
            //调用DBL
            UserInfoBBL userInfoBBL = new UserInfoBBL();
            int result = userInfoBBL.judgeLogin(userName, realpasswrd);
            /* Console.WriteLine(v==null);
             Console.WriteLine("======="+v);*/

            switch (result)
            {
                case 0:
                    label3.ForeColor = Color.Red;
                    label3.Text = "用户名密码错误!";
                    break;
                case 1:
                    /* label3.ForeColor = Color.Green;
                     label3.Text = "登录成功!";*/

                    //登录成功，展示员工信息修改窗口
                    this.Hide();
                    UpdateUserInfoForm updateUserInfoForm = new UpdateUserInfoForm(this);
                    updateUserInfoForm.Show();
                    break;
                case 2:
                    label3.ForeColor = Color.Red;
                    label3.Text = "该账户未被授权，请使用经理账户登录！";
                    break;
            }
        }
    }
}
