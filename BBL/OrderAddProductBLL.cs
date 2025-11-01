using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class OrderAddProductBLL
    {
        //1.调用DAL根据订单号和商品编号查询商品下单数量
        public int SelectProductCounBLL(int orderId, int proId)
        {
            OrderAddProductDAL orderAddProductDAL = new OrderAddProductDAL();
           object v= orderAddProductDAL.SelectProductCountDAL(orderId, proId);

            if(int.Parse(v.ToString())==0)//次订单未下单过次商品
            {
              return  orderAddProductDAL.InsertProductToOrderDAL(orderId, proId);
            }
            else//商品已经下过订单，增加数量
            {
              return  orderAddProductDAL.UpdateProductToOrderDAL(orderId, proId);
               
            }
        }

        //2.掉用DAL查询订单下所有已下单商品信息
        public DataTable SelectProductInfoOrderedBLL(int orderId)
        {
            OrderAddProductDAL orderAddProductDAL = new OrderAddProductDAL();
           return orderAddProductDAL.SelectProductInfoOrderedDAL(orderId);
        }

        //3.调用DAL查询下单的商品数量和总价格
        public void SelectProductCountAndSumPriceDAL(int orderId, out int productCount,out int sumPrice)
        {
            OrderAddProductDAL orderAddProductDAL = new OrderAddProductDAL();
            orderAddProductDAL.SelectProductCountAndSumPriceDAL(orderId, out productCount, out sumPrice);
        }

        //4.调用根据座位id查询最新的订单号
        public object SelectOrderIdByDeskIdBLL(int deskId)
        {
            OrderAddProductDAL orderAddProductDAL = new OrderAddProductDAL();
           return orderAddProductDAL.SelectOrderIdByDeskIdDAL(deskId);
        }
    }
}
