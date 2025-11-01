using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class OrderPayDTO
    {
        public int OrderId { get; set; }
        public string DeskName { get; set; }
        public int TotalMoney { get; set; }

        public OrderPayDTO(int orderId, string deskName, int totalMoney)
        {
            OrderId = orderId;
            DeskName = deskName;
            TotalMoney = totalMoney;
        }
    }
}
