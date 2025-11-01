using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class ProductInfoBBL
    {
        //调用DAL查询商品类别
        public DataTable GetCategoryInfo()
        {
            ProductdInfoDAL productdInfoDAL = new ProductdInfoDAL();
            return productdInfoDAL.SelectCategory();
        }
        //调用DAL根据选中的商品类别id展示对应商品信息
        public DataTable GetProductsByCategory(int catID)
        {
            ProductdInfoDAL productInfoDAL = new ProductdInfoDAL();
            return productInfoDAL.SelectProductsByCategory(catID);
        }

        //根据商品编号或商品名查询商品信息
        public DataTable GetProductByIDorName(string content)
        {
            ProductdInfoDAL productInfoDAL = new ProductdInfoDAL();
            bool b = int.TryParse(content, out int id);
            if(b)//输入的是数字
            {
               return productInfoDAL.SelectProductById(id);
            }
            else
            {
                return productInfoDAL.SelectProductByContent(content);
            }
        }

        //查询所有商品信息
        public DataTable GetAllProduct()
        {
            ProductdInfoDAL productInfoDAL = new ProductdInfoDAL();
            return productInfoDAL.SelectAllProducts();
        }

        //调用DAL，根据商品类别编号删除商品类别和对应的商品(逻辑删除)
        public int DeleteProductBBL(int catID)
        {
            ProductdInfoDAL productdInfoDAL = new ProductdInfoDAL();
           return productdInfoDAL.DeleteProductDAL(catID);
        }

        //调用DAL，添加或者修改商品类别
        public int AddOrUpdateCategory(ProductInfoEntity productInfoEntity,string tab)
        {
            ProductdInfoDAL productdInfoDAL = new ProductdInfoDAL();
            if(tab=="添加")
            {
               return productdInfoDAL.InsertCategoryDAL(productInfoEntity);
            }
            else
            {
              return productdInfoDAL.UpdateCategoryDAL(productInfoEntity);
            }
        }

    }
}
