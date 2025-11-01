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
    public partial class UpdateAndAddCategoryForm : Form
    {
        public UpdateAndAddCategoryForm()
        {
            InitializeComponent();
        }


        //提交按钮
        private void button1_Click(object sender, EventArgs e)
        {
            ProductInfoEntity productInfoEntity = new ProductInfoEntity();
            productInfoEntity.CatName = txtCname.Text;
            productInfoEntity.Remark = txtDesc.Text;
            productInfoEntity.SubTime = registDate.Value;
            productInfoEntity.DelFlag = radioButton1.Checked == true ? 1 : 0;
            /*Console.WriteLine("==========");
            Console.WriteLine(txtCid.Text=="");*/
            if (txtCid.Text != "")
            {
                productInfoEntity.CatId = int.Parse(txtCid.Text);
            }


            ProductInfoBBL productInfoBBL = new ProductInfoBBL();
            int result = productInfoBBL.AddOrUpdateCategory(productInfoEntity, this.Text);

            if (result > 0)
            {
                MessageBox.Show("添加/修改成功");
                this.DialogResult = DialogResult.OK;
            }
        }

        public void GetValue(ProductInfoEntity productInfoEntity)
        {
            txtCid.Text =productInfoEntity.CatId.ToString();
            txtCname.Text = productInfoEntity.CatName;
            txtDesc.Text = productInfoEntity.Remark;
            registDate.Value = productInfoEntity.SubTime;
        }
    }
}
