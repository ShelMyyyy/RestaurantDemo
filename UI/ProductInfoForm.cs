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
    public partial class ProductInfoForm : Form
    {
        ProductInfoBBL _productInfoBBL = new ProductInfoBBL();
        public ProductInfoForm()
        {
            InitializeComponent();
        }

        private void ProductInfoForm_Load(object sender, EventArgs e)
        {
            ShowProductInfo();
        }

        //加载商品类别信息
        private void ShowProductInfo()
        {
            DataTable dt = _productInfoBBL.GetCategoryInfo();
            dgvCategoryInfo.DataSource = dt;
        }


        private void dgvCategoryInfo_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                //根据行数据拿到类别编号
                int catID = int.Parse(dgvCategoryInfo.SelectedRows[0].Cells["Column1"].Value.ToString());
                //调用BBL根据编号展示商品信息
                DataTable dataTable = _productInfoBBL.GetProductsByCategory(catID);
                dgvProductInfo.DataSource = dataTable;
            }
            catch { }
        }

        //根据编号或者文字搜索商品
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            //获取输入的值
            string content = txtSearch.Text;
            //调用BBL查询
            DataTable dt = _productInfoBBL.GetProductByIDorName(content);
            dgvProductInfo.DataSource = dt;
        }


        //显示所有商品
        private void btnShowAllProductInfo_Click(object sender, EventArgs e)
        {
           DataTable dt= _productInfoBBL.GetAllProduct();
            dgvProductInfo.DataSource = dt;
        }


        //删除商品类别
        private void benDeleteCategory_Click(object sender, EventArgs e)
        {
            //根据行数据拿到类别编号
            int catID = int.Parse(dgvCategoryInfo.SelectedRows[0].Cells["Column1"].Value.ToString());
            //Console.WriteLine("======="+catID);

            //调用BBL
          int result=  _productInfoBBL.DeleteProductBBL(catID);
            if(result>0)
            {
                ShowProductInfo();
                MessageBox.Show("删除成功");
            }
            else
            {
                MessageBox.Show("删除失败");
            }
        }


        //添加商品类别
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            UpdateAndAddCategoryForm updateAndAddCategoryForm = new UpdateAndAddCategoryForm();

            updateAndAddCategoryForm.Text = "添加";
           DialogResult dialogResult= updateAndAddCategoryForm.ShowDialog();
            if(dialogResult==DialogResult.OK)
            {
                ShowProductInfo();
            }
        }

        Action<ProductInfoEntity> action;
        //修改商品类别
        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            //拿到选择行数据
            DataGridViewRow dataGridViewRow = dgvCategoryInfo.SelectedRows[0];
            int catID =Convert.ToInt32( dataGridViewRow.Cells["Column1"].Value);
            string catName =dataGridViewRow.Cells["Column2"].Value.ToString();
            string remark =dataGridViewRow.Cells["Column3"].Value.ToString();
            DateTime dateTime =Convert.ToDateTime(dataGridViewRow.Cells["Column5"].Value);

            ProductInfoEntity productInfoEntity = new ProductInfoEntity(catName, remark, dateTime, catID);

            UpdateAndAddCategoryForm updateAndAddCategoryForm = new UpdateAndAddCategoryForm();
            updateAndAddCategoryForm.Text = "修改";

            action = updateAndAddCategoryForm.GetValue;
            action.Invoke(productInfoEntity);

            DialogResult dialogResult = updateAndAddCategoryForm.ShowDialog();
            
            if (dialogResult == DialogResult.OK)
            {
                ShowProductInfo();
            }
        }
    }
}
