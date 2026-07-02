using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersShop
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int ClientID { get; set; } // Внешний ключ к Client
        public DateTime OrderDate { get; set; } // DATE в БД
        public int BouquetID { get; set; } // Внешний ключ к Bouquet
        public string Status { get; set; } // Статус заказа

        // Навигация (опционально, для удобства работы)
        public Clients Client { get; set; }
        public Bouquets Bouquet { get; set; }
    }
}

