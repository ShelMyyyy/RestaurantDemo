using BBL;
using Common;
using Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UI
{
    public partial class UpdateUserInfoForm : Form
    {
        UserLoginForm _userLoginForm;
        
        public UpdateUserInfoForm()
        {
            InitializeComponent();
        }

        public UpdateUserInfoForm(UserLoginForm userLoginForm):this()
        {
            _userLoginForm = userLoginForm;
        }
        private void UpdateUserInfoForm_Load(object sender, EventArgs e)
        {
            //加载窗体后 控件绑定数据源
            ShowUserInfo();

        }

        //控件绑定数据源并展示
        private void ShowUserInfo()
        {
            UserInfoBBL userInfoBBL = new UserInfoBBL();
            dgvUserInfo.DataSource = userInfoBBL.ShowAllUserInfo();
        }

        
        //窗体2关闭后也关闭窗体1
        private void UpdateUserInfoForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(_userLoginForm!=null)
            {
                _userLoginForm.Close();
            }           
        }


        //双击选定数据行时 展示选定数据
        private void dgvUserInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewSelectedCellCollection selectedCells = dgvUserInfo.SelectedCells;
            /* Console.WriteLine(selectedCells[0].Value.ToString ());
             Console.WriteLine(selectedCells[1].Value.ToString ());
             Console.WriteLine(selectedCells[2].Value.ToString ());
             Console.WriteLine(selectedCells[3].Value.ToString ());
             Console.WriteLine(selectedCells[4].Value.ToString ());*/
            //获取双击时选中的数据并展示
            textBox1.Text = selectedCells[0].Value.ToString();
            textBox2.Text = selectedCells[1].Value.ToString();
            textBox3.Text = selectedCells[2].Value.ToString();
            textBox4.Text = selectedCells[3].Value.ToString();
           
            radioButton1.Checked = selectedCells[4].Value.ToString()=="员工"?true:false;
            radioButton2.Checked = selectedCells[4].Value.ToString()=="经理"?true:false;


        }


        //修改数据按钮
        private void button2_Click(object sender, EventArgs e)
        {
            //获取需要修改的信息
            string uid = textBox1.Text;
            string userName = textBox2.Text;
            string psw = textBox3.Text;
            string position = radioButton1.Checked == true ? "员工" : "经理";
            string realName = textBox4.Text;

            //将信息存储到实体类中
            UpdatedUserInfoEntity updatedUserInfoEntity = new UpdatedUserInfoEntity(userName, psw, realName, position, uid);

            //调用BBL修改
            Console.WriteLine("1=============================");
            Console.WriteLine(updatedUserInfoEntity.UserName);
            Console.WriteLine(updatedUserInfoEntity.Psw);
            Console.WriteLine(updatedUserInfoEntity.RealName);
            Console.WriteLine(updatedUserInfoEntity.Position);
            Console.WriteLine(updatedUserInfoEntity.Uid);
            UserInfoBBL userinfobbl = new UserInfoBBL();
           int result= userinfobbl.UpdateSingleUserInfo(updatedUserInfoEntity);
            Console.WriteLine("======"+result);
            if(result>0)
            {
                RefreshInfo();
                MessageBox.Show("修改成功");

            }
        }

        //刷新员工信息
        public void RefreshInfo()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            ShowUserInfo();
        }


        //添加员工信息按钮
        private void button1_Click(object sender, EventArgs e)
        {
            //1.获取需要添加的员工信息
            string username = textBox2.Text;
            string password = textBox3.Text;
            //将新员工密码进行MD5加密后存入数据库
            string newPsssword = MD5Helper.Compute(password);

            string realname = textBox4.Text;
            string position = radioButton1.Checked == true ? "员工" : "经理";

            NewUserInfoEntity newUserInfoEntity = new NewUserInfoEntity(username, newPsssword, realname, position);
            //调用BBL添加新员工
            UserInfoBBL userinfoBBL = new UserInfoBBL();
          int result= userinfoBBL.InsertNewUser(newUserInfoEntity);

            if(result>0)
            {
                MessageBox.Show("添加成功");
                RefreshInfo();
            }
            else
            {
                MessageBox.Show("添加失败");
            }
        
        }


        //删除员工按钮
        private void button3_Click(object sender, EventArgs e)
        {
            //获取选中行信息
            DataGridViewRow dataGridViewRow = dgvUserInfo.SelectedRows[0];
            //获取uid
           int uid=int.Parse(dataGridViewRow.Cells["uid"].Value.ToString());
            //调用BBL删除数据
            UserInfoBBL userinfoBBL = new UserInfoBBL();
           int result= userinfoBBL.DeleteUser(uid);
            if(result>0)
            {
                RefreshInfo();
                MessageBox.Show("删除成功");
            }
            else
            {
                MessageBox.Show("删除失败");
            }
        }
    }
}
