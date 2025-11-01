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
    public partial class RMSLoginForm : Form
    {
        public RMSLoginForm()
        {
            InitializeComponent();
        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            UserLoginForm userLoginForm = new UserLoginForm();
            userLoginForm.Show();
        }

        private void RMSLoginForm_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = AuthCodeHelper.ShowAuthCode();
        }

        //单击时重新生成验证码
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = AuthCodeHelper.ShowAuthCode();
        }



        //登录按钮
        private void button1_Click(object sender, EventArgs e)
        {
            //1.获取登录信息
            string userName = textBox1.Text;
            string psw = textBox2.Text;
            string realpasswrd = MD5Helper.Compute(psw);
            string inputcode = textBox3.Text;

            //2.判断登录情况  0:密码错误，登录失败 1：登录成功 2：验证码错误
            //调用DBL
            UserInfoBBL userInfoBBL = new UserInfoBBL();
            int result = userInfoBBL.RMSLogin(userName, realpasswrd, inputcode);
            /* Console.WriteLine(v==null);
             Console.WriteLine("======="+v);*/

            switch (result)
            {
                case 0:
                    label4.ForeColor = Color.Red;
                    label4.Text = "用户名密码错误!";
                    break;
                case 1:  //登录成功
                    this.Hide();
                    RMSMainForm rMSMainForm = new RMSMainForm(this);
                    rMSMainForm.Show();
                    break;
                case 2:
                    label4.ForeColor = Color.Red;
                    label4.Text = "验证码错误";
                    break;
            }
        }
    }
}
