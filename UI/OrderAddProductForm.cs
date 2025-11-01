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
    public partial class OrderAddProductForm : Form
    {
        ProductInfoBBL _productInfoBLL = new ProductInfoBBL();
        OrderAddProductBLL _orderAddProductBLL = new OrderAddProductBLL();
        private AddOrderInfoDTO _addOrderInfoDTO;
        public OrderAddProductForm()
        {
            InitializeComponent();
        }

        public OrderAddProductForm(AddOrderInfoDTO addOrderInfoDTO):this()
        {
            _addOrderInfoDTO =addOrderInfoDTO;
        }

        private void OrderAddProductForm_Load(object sender, EventArgs e)
        {
            label10.Text = _addOrderInfoDTO.RoomName;
            label9.Text = _addOrderInfoDTO.DeskName;
            ShowAllProductInfo();
            DataTable dataTable = _orderAddProductBLL.SelectProductInfoOrderedBLL(_addOrderInfoDTO.OrderId);
            dgvROrderProduct.DataSource = dataTable;
        }


        //展示所有商品信息
        private void ShowAllProductInfo()
        {
            //查询所有商品信息并展示
            DataTable dataTable = _productInfoBLL.GetAllProduct();
            dgvProductInfo.DataSource = dataTable;

            //查询商品类别
            DataTable categoryDt = _productInfoBLL.GetCategoryInfo();
            foreach (DataRow categoryInfo in categoryDt.Rows)//循环拿到商品类别表格的每一行
            {
                TreeNode categoruTreeNode = new TreeNode(categoryInfo["CatName"].ToString());//该行商品类别名称,创建父节点
                int catId = int.Parse(categoryInfo["CatId"].ToString());//该行商品类别id

                //根据商品类别id拿到该id下所有商品
                DataTable productDt = _productInfoBLL.GetProductsByCategory(catId);
                foreach (DataRow productInfo in productDt.Rows)
                {
                    TreeNode proTreeNode = new TreeNode(productInfo["ProName"].ToString());
                    categoruTreeNode.Nodes.Add(proTreeNode);
                }
                tvCategory.Nodes.Add(categoruTreeNode);//添加节点
            }

        }

        //搜索
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string content = txtSearch.Text;
            DataTable dataTable = _productInfoBLL.GetProductByIDorName(content);
            dgvProductInfo.DataSource = dataTable;
        }


        //双击为订单添加商品
        private void dgvProductInfo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //1.拿到双击时选择的商品编号
            DataGridViewRow dataGridViewRow = dgvProductInfo.SelectedRows[0];
           int proId=int.Parse(dataGridViewRow.Cells["ProId"].Value.ToString());
            //2.如果商品未下单，则新添加，已经下单过，增加下单数量
            _orderAddProductBLL.SelectProductCounBLL(_addOrderInfoDTO.OrderId, proId);

            //3.查询所有已下单商品信息
            DataTable dataTable = _orderAddProductBLL.SelectProductInfoOrderedBLL(_addOrderInfoDTO.OrderId);
            dgvROrderProduct.DataSource = dataTable;

            //4.查询下单商品的数量和总价格
            _orderAddProductBLL.SelectProductCountAndSumPriceDAL(_addOrderInfoDTO.OrderId, out int productCount, out int sumPrice);
            lblCount.Text = productCount.ToString();
            lblMoney.Text = sumPrice.ToString();
        }
    }
}
