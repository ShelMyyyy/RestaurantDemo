using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class ProductInfoEntity
    {
        public string CatName { get; set; }
        public string Remark { get; set; }
        public int DelFlag { get; set; }
        public DateTime SubTime { get; set; }
        public int CatId { get; set; }

        public ProductInfoEntity()
        {

        }

        public ProductInfoEntity(string catName, string remark, int delFlag, DateTime subTime)
        {
            this.CatName = catName;
            this.Remark = remark;
            this.DelFlag = delFlag;
            this.SubTime = subTime;
        }
        public ProductInfoEntity(string catName, string remark, DateTime subTime,int catId)
        {
            this.CatName = catName;
            this.Remark = remark;
            this.SubTime = subTime;
            this.CatId = catId;
        }
    }
}
