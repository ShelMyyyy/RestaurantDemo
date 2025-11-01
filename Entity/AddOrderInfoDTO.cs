using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class AddOrderInfoDTO
    {
        public string RoomName { get; set; }//开单桌子所在的房间名称
        public string DeskName { get; set; }//下单的桌子名称
        public int RoomMinConsumption { get; set; }//最低消费
        public DateTime SubTime { get; set; }//下单时间
        public String Remark { get; set; }//下单的备注
        public int NumberOfDiners { get; set; }//人数
        public int DeskId { get; set; }//座位ID
        public int OrderId { get; set; }//订单号


        public AddOrderInfoDTO()
        {
        }

        public AddOrderInfoDTO(string roomName, string deskName, int roomMinConsumption,int deskId,int orderId)
        {
            RoomName = roomName;
            DeskName = deskName;
            RoomMinConsumption = roomMinConsumption;
            DeskId = deskId;
            OrderId = orderId;
        }

        public AddOrderInfoDTO(DateTime subTime, string remark, int numberOfDiners)
        {
            SubTime = subTime;
            Remark = remark;
            NumberOfDiners = numberOfDiners;
        }
    }
}
