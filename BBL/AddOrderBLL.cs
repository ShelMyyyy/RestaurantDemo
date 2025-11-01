using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBL
{
    public class AddOrderBLL
    {
        //调用DAL插入新订单
        public object InsertOrderBLL(AddOrderInfoDTO addOrderInfoDTO)
        {
            AddOrderDAL addOrderDAL = new AddOrderDAL();
           return addOrderDAL.InsertOrderDAL(addOrderInfoDTO);
        }

        //调用DAL添加订单和桌子关系表信息
        public int InsertOrderId_DeskIdBLL(int orderId, int deskId)
        {
            AddOrderDAL addOrderDAL = new AddOrderDAL();
           return addOrderDAL.InsertOrderId_DeskIdDAL(orderId, deskId);
        }
        //调用DAL更改下单座位的状态
        public int UpdateDeskStateBLL(int deskId)
        {
            AddOrderDAL addOrderDAL = new AddOrderDAL();
           return addOrderDAL.UpdateDestStateDAL(deskId);
        }
    }
}
