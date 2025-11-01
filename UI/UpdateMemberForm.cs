using BBL;
using Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class UpdateMemberForm : Form
    {
        MemberInfo memberInfo;
        public UpdateMemberForm()
        {
            InitializeComponent();
        }

        public UpdateMemberForm(Func<MemberInfo> func):this()
        {
            memberInfo = func.Invoke();
        }

        private void UpdateMemberForm_Load(object sender, EventArgs e)
        {
            //调用BBL查询会员等级表
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            DataTable dataTable = memberInfoBBL.GetMemberType();
            cmbMemType.DisplayMember = "tname";
            cmbMemType.ValueMember = "tid";
            cmbMemType.DataSource = dataTable;

            txtMname.Text = memberInfo.Mname;
            rdoMan.Checked = memberInfo.Gender == "男" ? true : false;
            rdoWomen.Checked = memberInfo.Gender == "女" ? true : false;
            cmbMemType.SelectedValue = memberInfo.Type;
            txtDisount.Text = memberInfo.Discount.ToString();
            txtMoney.Text = memberInfo.Money.ToString();
            txtPoints.Text = memberInfo.Points.ToString();
            birDate.Value = memberInfo.Birthday;
            txtPhoneNum.Text = memberInfo.PhoneNum;
            registDate.Value = memberInfo.RegistDate;
            endDate.Value = memberInfo.EndDate;
            txtMid.Text = memberInfo.Mid.ToString();
        }


        //点击确定修改
        private void btnOk_Click(object sender, EventArgs e)
        {
            //获取修改后的所有会员信息
            int mid = Convert.ToInt32(txtMid.Text);
            string mname = txtMname.Text;
            string gender = rdoMan.Checked == true ? "男" : "女";
            int type = Convert.ToInt32(cmbMemType.SelectedValue);
            double discount = Convert.ToDouble(txtDisount.Text);
            double money = Convert.ToDouble(txtMoney.Text);
            int points = Convert.ToInt32(txtPoints.Text);
            DateTime birthday = birDate.Value;
            string phoneNum = txtPhoneNum.Text;
            DateTime registdate = registDate.Value;
            DateTime enddate = endDate.Value;

            //将信息存储到实体类中
            MemberInfo memberInfo = new MemberInfo(mid, mname, gender, type, discount, money, points,
                birthday, phoneNum, registdate, enddate);

            //调用BBL
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
          int result=  memberInfoBBL.UpdateMember(memberInfo);

            if(result>0)
            {
                MessageBox.Show("修改成功");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("修改失败");
            }

        }
    }
}
