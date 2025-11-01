using BBL;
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

namespace UI
{
    public partial class AddMemberForm : Form
    {
        public AddMemberForm()
        {
            InitializeComponent();
        }


        //增加会员
        private void btnOk_Click(object sender, EventArgs e)
        {
            //拿到新增会员的所有信息
            string mname = txtMname.Text;//会员姓名
            string gender = rdoMan.Checked == true ? "男" : "女";
            int type = int.Parse(cmbMemType.SelectedValue.ToString());
            double discount = Convert.ToDouble(txtDisount.Text);
            double money = Convert.ToDouble(txtMoney.Text);
            int point = int.Parse(txtPoints.Text);
            DateTime birthday = birDate.Value;
            string phoneNum = txtPhoneNum.Text;
            DateTime registdate = registDate.Value;
            DateTime enddate = endDate.Value;
            //将信息存储到实体类对象中
            MemberInfo memberInfo = new MemberInfo(mname, gender, type, discount, money, point, birthday, phoneNum, registdate, enddate);

            //调用BBL添加会员
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
           int result= memberInfoBBL.AddMember(memberInfo);
           if(result>0)
            {
                MessageBox.Show("添加成功");
                this.DialogResult = DialogResult.OK;
            }
           else
            {
                MessageBox.Show("添加失败");
            }


        }

        private void AddMemberForm_Load(object sender, EventArgs e)
        {
            //调用BBL查询会员等级表
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            DataTable dataTable = memberInfoBBL.GetMemberType();
            cmbMemType.DisplayMember = "tname";
            cmbMemType.ValueMember = "tid";
            cmbMemType.DataSource = dataTable;
            cmbMemType.SelectedIndex = 0;
        }

        //根据会员等级的改变，显示不同的折扣
        private void cmbMemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //当前选择的会员等级

            //Console.WriteLine(cmbMemType.Text); 
            int level = int.Parse(cmbMemType.SelectedValue.ToString());
            //调用BBL
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            string discount = memberInfoBBL.GetMemberDescription(level).ToString();//当前选择的会员等级对应的折扣
            txtDisount.Text = discount;

        }
    }
}
