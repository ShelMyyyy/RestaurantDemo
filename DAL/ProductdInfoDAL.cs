using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ProductdInfoDAL
    {
        //查询商品类别
        public DataTable SelectCategory()
        {
            string sql = "select CatId,CatName,Remark,SubTime from CategoryInfo where DelFlag=0;";
            return SQLHelper.GetFill(sql);
        }

        //根据选中的商品类别显示对应的商品信息
        public DataTable SelectProductsByCategory(int catId)
        {
            string sql = "select ProId,ProName,ProCost,ProSpell,ProPrice,ProUnit,Remark,SubTime,ProStock" +
                " from ProductInfo where DelFlag=0 and CatId=@catId;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@catId", catId);
            return SQLHelper.GetFill(sql, sQLiteParameter);
        }

        //根据商品ID查询商品信息
        public DataTable SelectProductById(int proID)
        {
            string sql = "select ProId,ProName,ProCost,ProSpell,ProPrice,ProUnit,Remark,SubTime,ProStock" +
                " from ProductInfo where DelFlag=0 and ProId=@ProId;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@ProId", proID);
            return SQLHelper.GetFill(sql, sQLiteParameter);
        }
        //根据输入的文字查询商品信息
        public DataTable SelectProductByContent(string content)
        {
            string sql = "select ProId,ProName,ProCost,ProSpell,ProPrice,ProUnit,Remark,SubTime,ProStock" +
                " from ProductInfo where DelFlag=0 and ProName like @ProName;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@ProName", "%" + content + "%");
            return SQLHelper.GetFill(sql, sQLiteParameter);
        }

        //查询所有商品信息
        public DataTable SelectAllProducts()
        {
            string sql = "select ProId,ProName,ProCost,ProSpell,ProPrice,ProUnit,Remark,SubTime,ProStock" +
                " from ProductInfo where DelFlag=0;";
            return SQLHelper.GetFill(sql);
        }

        //根据商品类别编号删除商品类别和对应的商品(逻辑删除)
        public int DeleteProductDAL(int catID)
        {
            string sql1 = "update CategoryInfo set DelFlag=1 where CatId=@catID;";
            string sql2 = "update ProductInfo set DelFlag=1 where CatId=@catID;";
            SQLiteParameter sQLiteParameter = new SQLiteParameter("@catID", catID);

            int v1 = SQLHelper.GetExecuteNonQuery(sql1, sQLiteParameter);
            int v2 = SQLHelper.GetExecuteNonQuery(sql2, sQLiteParameter);
            return v1 + v2;
        }

        //添加商品类别
        public int InsertCategoryDAL(ProductInfoEntity productInfoEntity)
        {
            string sql = "insert into CategoryInfo(CatName,Remark,DelFlag,SubTime) " +
                "values (@CatName,@Remark,@DelFlag,@SubTime);";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@CatName",productInfoEntity.CatName),
                new SQLiteParameter("@Remark",productInfoEntity.Remark),
                new SQLiteParameter("@DelFlag",productInfoEntity.DelFlag),
                new SQLiteParameter("@SubTime",productInfoEntity.SubTime)
            };
           return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }

        //修改商品类别
        public int UpdateCategoryDAL(ProductInfoEntity productInfoEntity)
        {
            string sql = "update CategoryInfo set CatName=@CatName,Remark=@Remark,SubTime=@SubTime,DelFlag=@DelFlag where CatId=@CatId;";
            SQLiteParameter[] sQLiteParameters =
            {
                new SQLiteParameter("@CatName",productInfoEntity.CatName),
                new SQLiteParameter("@Remark",productInfoEntity.Remark),
                new SQLiteParameter("@SubTime",productInfoEntity.SubTime),
                new SQLiteParameter("@CatId",productInfoEntity.CatId),
                new SQLiteParameter("@DelFlag",productInfoEntity.DelFlag)
            };
            return SQLHelper.GetExecuteNonQuery(sql, sQLiteParameters);
        }
    }
}
