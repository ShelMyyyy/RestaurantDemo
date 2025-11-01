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
    public partial class OrderPayForm : Form
    {
        OrderPayDTO _orderPayDTO;
        OrderAddProductBLL _orderAddProductBLL = new OrderAddProductBLL();
        OrderPayBLL _orderPayBLL = new OrderPayBLL();
        public OrderPayForm()
        {
            InitializeComponent();
        }
        public OrderPayForm(OrderPayDTO orderPayDTO) : this()
        {
            _orderPayDTO = orderPayDTO;
        }

        private void OrderPayForm_Load(object sender, EventArgs e)
        {
            label2.Text = _orderPayDTO.OrderId.ToString();
            label3.Text = _orderPayDTO.DeskName.ToString();
            label5.Text = _orderPayDTO.TotalMoney.ToString();
            label13.Text = label5.Text;
            label14.Text = label5.Text;
            DataTable dt = _orderAddProductBLL.SelectProductInfoOrderedBLL(_orderPayDTO.OrderId);
            dgvROrderProduct.DataSource = dt;
        }


        //搜索会员
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string phoneNum = textBox1.Text;
            DataTable dt = _orderPayBLL.SelectMemberInfoByPhoneNum(phoneNum);
            if(dt.Rows.Count!=0)//是会员
            {
                DataRow memberInfoRow = dt.Rows[0];
                string name = memberInfoRow["mname"].ToString();
                double money = Convert.ToDouble(memberInfoRow["money"].ToString());
                double discount= Convert.ToDouble(memberInfoRow["discount"].ToString());
                label16.Text = name;
                label8.Text = money.ToString();
                label10.Text = discount.ToString();
                label14.Text = (int.Parse(label13.Text) * discount * 0.1).ToString();
                //Console.WriteLine(name);
            }
        }


        //结账
        private void button1_Click(object sender, EventArgs e)
        {

            //1.会员
            //MemberInfo表：更改余额、更改积分
            //DeskInfo表：更改座位状态为空闲、
            //OrderInfo表：更改订单状态、结束时间、订单金额、折扣

            //2.非会员
            //DeskInfo表：更改座位状态为空闲、
            //OrderInfo表：更改订单状态、结束时间、订单金额、折扣
        }
    }
}
