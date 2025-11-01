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
    public partial class AddOrderForm : Form
    {
        int _deskId;//下单的座位号
        AddOrderBLL _addOrderBLL = new AddOrderBLL();
        AddOrderInfoDTO _addOrderInfoDTO;
        public AddOrderForm()
        {
            InitializeComponent();
        }

        private void AddOrderForm_Load(object sender, EventArgs e)
        {

        }

        public void GetValue(AddOrderInfoDTO addOrderInfoDTO)
        {
            label6.Text = addOrderInfoDTO.RoomName;//下单的房间名称
            label7.Text = addOrderInfoDTO.DeskName;//下单的房间号
            label10.Text = addOrderInfoDTO.RoomMinConsumption.ToString();//下单房间的最低消费
            _deskId = addOrderInfoDTO.DeskId;//下单的座位号
            _addOrderInfoDTO = addOrderInfoDTO;
        }


        //确定下单按钮
        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtPersonCount.Text == "")
            {
                return;
            }
            int numberOfDiners = int.Parse(txtPersonCount.Text);//顾客人数
            
            string remark = txtDescription.Text;//下单的备注
            AddOrderInfoDTO addOrderInfoDTO = new AddOrderInfoDTO(DateTime.Now, remark, numberOfDiners);

            //调用BLL添加新订单
            int orderId = int.Parse(_addOrderBLL.InsertOrderBLL(addOrderInfoDTO).ToString());//最新的订单号
            _addOrderInfoDTO.OrderId = orderId;


            //调用BLL添加订单和桌子关系表信息
            int result1 = _addOrderBLL.InsertOrderId_DeskIdBLL(orderId, _deskId);
            //更改座位状态
            int result2 = _addOrderBLL.UpdateDeskStateBLL(_deskId);
            if (result1 + result2 > 1)
            {
                MessageBox.Show("开单成功");
                this.DialogResult = DialogResult.OK;
            }

           if( ckbMeal.Checked == true)//如果下单后开始点餐
            {
                OrderAddProductForm orderAddProductForm = new OrderAddProductForm(_addOrderInfoDTO);
                orderAddProductForm.Show();
            }


        }
        //取消按钮
        private void btncancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }
    }
}
