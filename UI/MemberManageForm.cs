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
    public partial class MemberManageForm : Form
    {
        public int _currentPage;//当前是第几页
        public int _TotalPages;//总页数
        public int _TotalMemberCount;//会员总数量
        public int _eachPageCount = 7;//每页显示的数量

        public MemberManageForm()
        {
            InitializeComponent();
        }
        private void MemberManageForm_Load(object sender, EventArgs e)
        {
            _currentPage = 1;//初始展示第1页
            RefreshMemberInfo(_currentPage, _eachPageCount);

            comboBox1.Items.AddRange(new string[] { "1", "2", "5", "10", "20", "50", "100" });
            comboBox1.SelectedIndex = 0;
        }
        //刷新信息页面
        public void RefreshMemberInfo(int currentPage, int eachPageCount)
        {
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            DataTable dt = memberInfoBBL.ShowCurrentPageMemberInfo(currentPage, eachPageCount);
            dgvMemmber.DataSource = dt;

            _TotalMemberCount = memberInfoBBL.GetMemberCount();//会员总数
            label6.Text = _TotalMemberCount.ToString();//显示会员总数量
            _TotalPages = (int)Math.Ceiling((_TotalMemberCount * 1.0 / _eachPageCount));
            label4.Text = _TotalPages.ToString();//显示总页数

        }
        //上一页
        private void button2_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                label2.Text = _currentPage.ToString();
                RefreshMemberInfo(_currentPage, _eachPageCount);
            }
        }
        //下一页
        private void button3_Click(object sender, EventArgs e)
        {
            if (_currentPage < _TotalPages)
            {
                _currentPage++;
                label2.Text = _currentPage.ToString();
                RefreshMemberInfo(_currentPage, _eachPageCount);
            }
        }
        //添加会员按钮
        private void btnAddMemMber_Click(object sender, EventArgs e)
        {
            AddMemberForm addMemberForm = new AddMemberForm();
            DialogResult dialogResult = addMemberForm.ShowDialog();//以对话框形式展现
            if (dialogResult == DialogResult.OK)
            {
                //刷新页面
                RefreshMemberInfo(_currentPage, _eachPageCount);
            }
        }
        //选择展示第几页
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = Convert.ToInt32(comboBox1.SelectedItem);
            if (i <= _TotalPages)
            {
                _currentPage = i;
                RefreshMemberInfo(_currentPage, _eachPageCount);
                return;
            }
            comboBox1.SelectedIndex = 0;
        }
        //修改会员信息按键
        private void btnUpdateMember_Click(object sender, EventArgs e)
        {
            UpdateMemberForm updateMemberForm = new UpdateMemberForm(GetSelectValue);
            DialogResult dialogResult = updateMemberForm.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                //刷新页面
                RefreshMemberInfo(_currentPage, _eachPageCount);
            }

        }
        //获得要修改时选中行的会员信息存储到MemberInfo对象中
        public MemberInfo GetSelectValue()
        {
            DataGridViewRow row = dgvMemmber.SelectedRows[0];

            int mid = Convert.ToInt32(row.Cells["mid"].Value);
            string mname = row.Cells["mname"].Value.ToString();
            string gender = row.Cells["gender"].Value.ToString();
            int type = Convert.ToInt32(row.Cells["type"].Value);
            double discount = Convert.ToDouble(row.Cells["discount"].Value);
            double money = Convert.ToDouble(row.Cells["money"].Value);
            int points = Convert.ToInt32(row.Cells["points"].Value);
            DateTime birthday = Convert.ToDateTime(row.Cells["birthday"].Value);
            string phoneNum = row.Cells["phoneNum"].Value.ToString();
            DateTime registDate = Convert.ToDateTime(row.Cells["registDate"].Value);
            DateTime endDate = Convert.ToDateTime(row.Cells["endDate"].Value);

            //将信息存储到实体类中
            MemberInfo memberInfo = new MemberInfo(mid, mname, gender, type, discount, money, points,
                birthday, phoneNum, registDate, endDate);
            return memberInfo;

        }

        //删除会员按键       
        private void btnDelete_Click(object sender, EventArgs e)
        {
            //拿到需要删除行的会员的mid
            DataGridViewRow row = dgvMemmber.SelectedRows[0];
            int mid = Convert.ToInt32(row.Cells["mid"].Value);

            //调用BBL删除 (逻辑上删除，实际仍然在数据库中)
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            int result = memberInfoBBL.DeleteMember(mid);
            if (result > 0)
            {
                RefreshMemberInfo(_currentPage, _eachPageCount);
                MessageBox.Show("删除成功");
            }
            else
            {
                MessageBox.Show("删除失败");
            }
        }


        //根据姓名或者编号查询
        private void button5_Click(object sender, EventArgs e)
        {
            MemberInfoBBL memberInfoBBL = new MemberInfoBBL();
            //获取需要查询的数据
            string text = textBox1.Text.Trim();
            bool result = int.TryParse(text, out int mid);
            if (result == true)//输入的是数字
            {
                DataTable dt = memberInfoBBL.QueryByMidBBL(mid);
                dgvMemmber.DataSource = dt;
            }
            else
            {
                DataTable dt = memberInfoBBL.QueryByMnameBBL(text);
                dgvMemmber.DataSource = dt;
            }
        }


        //显示全部
        private void button4_Click(object sender, EventArgs e)
        {
            RefreshMemberInfo(_currentPage, _eachPageCount);
        }
    }
}
