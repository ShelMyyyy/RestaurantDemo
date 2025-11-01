using BBL;
using Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class RMSMainForm : Form
    {
        private RMSLoginForm _rmsLoginForm;
        DeskInfoBLL _deskInfoBLL = new DeskInfoBLL();
        RoomInfoBLL _roomInfoBLL = new RoomInfoBLL();
        OrderAddProductBLL _orderAddProductBLL = new OrderAddProductBLL();
        AddOrderInfoDTO _addOrderInfoDTO;
        OrderPayDTO _orderPayDTO;
        private int _orderId;
        public RMSMainForm()
        {
            InitializeComponent();
        }
        private void RMSMainForm_Load(object sender, EventArgs e)
        {
            ShowRoomAndDeskInfo();
        }

        private void ShowRoomAndDeskInfo()
        {
            //调用BLL查询所有房间信息
            DataTable roomDataTable = _roomInfoBLL.SelectAllRoomInfoBLL();

            DataRowCollection rows = roomDataTable.Rows;//房间信息的行数据
            foreach (DataRow roomRow in rows)
            {
                string roomName = roomRow["RoomName"].ToString();//循环拿到每一个等级的房间名字
                int roomId = int.Parse(roomRow["RoomId"].ToString());//拿到该房间id

                //调用BLL根据roomid查询这个房间下的所有桌子
                DataTable deskDataTable = _deskInfoBLL.SelectDeskInfoByRoomIdBLL(roomId);

                //为每个房间创建一个标签对象
                TabPage tabpage = new TabPage(roomName);
                //每个标签的Tag属性设置为对应的房间行数据
                tabpage.Tag = roomRow;
                ListView listView = new ListView();//创建ListView控件
                //设置属性
                listView.View = View.LargeIcon;//大图标显示
                listView.LargeImageList = imageList1;
                listView.Dock = DockStyle.Fill;//填满父容器
                for (int i = 0; i < deskDataTable.Rows.Count; i++)
                {
                    DataRow dataRow = deskDataTable.Rows[i];//拿到每行桌子信息

                    ListViewItem listViemItme = new ListViewItem();
                    listViemItme.Text = dataRow["DeskName"].ToString();
                    listViemItme.ImageIndex = int.Parse(dataRow["DeskState"].ToString());
                    listViemItme.Tag = dataRow;
                    listView.Items.Add(listViemItme);
                }
                tabpage.Controls.Add(listView);


                tabControl.TabPages.Add(tabpage);//为每一个房间创建一个tabpage，并添加
            }
        }


        public RMSMainForm(RMSLoginForm rmsLoginForm):this()
        {
            _rmsLoginForm = rmsLoginForm;
        }

        //餐厅管理系统关闭时，整个系统关闭
        private void RMSMainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
           // _rmsLoginForm.Close();
        }


        //单击进入会员管理页面
        private void btnMemmber_Click(object sender, EventArgs e)
        {
            MemberManageForm memberManageForm = new MemberManageForm();
            memberManageForm.ShowDialog();
        }

        //进入商品管理页面
        private void button1_Click(object sender, EventArgs e)
        {
            ProductInfoForm productInfoForm = new ProductInfoForm();
            productInfoForm.ShowDialog();
        }

        //顾客开单按钮
        private void btnBiling_Click(object sender, EventArgs e)
        {
            //1.没有选择任何桌子时，不能开单
            TabPage selectTab = tabControl.SelectedTab;//获取选中的标签页
            
            ListView listView = (ListView)selectTab.Controls[0];//

            int count= listView.SelectedItems.Count;
            if(count==0)
            {
                MessageBox.Show("未选择不能开单");
                return;
            }
            //2.桌子状态为1时，为已开单状态，不允许再次开单
            ListViewItem listViewItem = listView.SelectedItems[0];
            DataRow deskDr = listViewItem.Tag as DataRow;
            //Console.WriteLine(dr["DeskState"]); 
            if(deskDr["DeskState"].ToString()=="1")
            {
                MessageBox.Show("该座位已被下单，请重新选择");
                return;
            }

            //3.选择了空闲桌子时，可以开单
            DataRow roomDr = selectTab.Tag as DataRow;
            string roomName = roomDr["RoomName"].ToString();//选择的包房名称
            string deskName = deskDr["DeskName"].ToString();//选择的座位名称
            int roomMinConsumption = int.Parse(roomDr["RoomMinConsumption"].ToString());//选择的包房的最低消费
            int deskId = int.Parse(deskDr["DeskId"].ToString());//选择的座位的id
            _orderId = int.Parse(_orderAddProductBLL.SelectOrderIdByDeskIdBLL(deskId).ToString());//订单ID
            _addOrderInfoDTO = new AddOrderInfoDTO(roomName, deskName, roomMinConsumption, deskId,_orderId);
            

            //展示下单的窗口
            AddOrderForm addOrderForm = new AddOrderForm();
            addOrderForm.GetValue(_addOrderInfoDTO);//将选择下单的包房名称、座位名称和最低消费传给下单窗口
           DialogResult dialogResult= addOrderForm.ShowDialog();

            if(dialogResult==DialogResult.OK)
            {
                tabControl.TabPages.Clear();
                ShowRoomAndDeskInfo();
            }
        }


        //增加消费
        private void btnMoney_Click(object sender, EventArgs e)
        {
            //1.没有选择任何桌子时，不能增加消费
            TabPage selectTab = tabControl.SelectedTab;//获取选中的标签页

            ListView listView = (ListView)selectTab.Controls[0];//

            int count = listView.SelectedItems.Count;
            if (count == 0)
            {
                MessageBox.Show("请选择座位");
                return;
            }
            //2.座位状态为0时，没有下单，不能选择
            ListViewItem listViewItem = listView.SelectedItems[0];
            DataRow deskDr = listViewItem.Tag as DataRow;
            //Console.WriteLine(dr["DeskState"]); 
            if (deskDr["DeskState"].ToString() == "0")
            {
                MessageBox.Show("座位未开单");
                return;
            }

            //3.座位已开单状态 调用BLL查询相关数据
            
            DataRow roomDr = selectTab.Tag as DataRow;
            string roomName = roomDr["RoomName"].ToString();//选择的包房名称
            string deskName = deskDr["DeskName"].ToString();//选择的座位名称
            int roomMinConsumption = int.Parse(roomDr["RoomMinConsumption"].ToString());//选择的包房的最低消费
            int deskId = int.Parse(deskDr["DeskId"].ToString());//选择的座位的id
            _orderId = int.Parse(_orderAddProductBLL.SelectOrderIdByDeskIdBLL(deskId).ToString());//订单ID
            _addOrderInfoDTO = new AddOrderInfoDTO(roomName, deskName, roomMinConsumption, deskId, _orderId);


            OrderAddProductForm orderAddProductForm = new OrderAddProductForm(_addOrderInfoDTO);
            orderAddProductForm.ShowDialog();

        }


        //订单结算
        private void btnJieZhang_Click(object sender, EventArgs e)
        {
            //1.获取选择的标签页
            TabPage selectTab = tabControl.SelectedTab;
            //2.获取选择的listview控件
            ListView listView = (ListView)selectTab.Controls[0];
            int count = listView.SelectedItems.Count;
            if (count == 0)
            {
                MessageBox.Show("请选择座位");
                return;
            }
            //3.座位状态为0时，没有下单，不能选择
            ListViewItem listViewItem = listView.SelectedItems[0];
            DataRow deskDr = listViewItem.Tag as DataRow;
            //Console.WriteLine(dr["DeskState"]); 
            if (deskDr["DeskState"].ToString() == "0")
            {
                MessageBox.Show("座位未开单");
                return;
            }


            //4.查询相关数据
            DataRow roomDr = selectTab.Tag as DataRow;
            string roomName = roomDr["RoomName"].ToString();//选择的包房名称
            string deskName = deskDr["DeskName"].ToString();//选择的座位名称
            int roomMinConsumption = int.Parse(roomDr["RoomMinConsumption"].ToString());//选择的包房的最低消费
            int deskId = int.Parse(deskDr["DeskId"].ToString());//选择的座位的id
            _orderId = int.Parse(_orderAddProductBLL.SelectOrderIdByDeskIdBLL(deskId).ToString());//订单ID


            _orderAddProductBLL.SelectProductCountAndSumPriceDAL(_orderId, out int productCount, out int sumPrice);
            _orderPayDTO = new OrderPayDTO(_orderId, deskName, sumPrice);
            OrderPayForm orderPayForm = new OrderPayForm(_orderPayDTO);
            orderPayForm.ShowDialog();
        }
    }
}
