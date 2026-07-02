using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersShop
{
    internal class BouquetComposition
    {
        public int BouquetID { get; set; } // Внешний ключ к Bouquet
        public int FlowerID { get; set; }  // Внешний ключ к Flower
        public int Quantity { get; set; }   // Количество цветов данного типа в букете

        public Bouquets Bouquet { get; set; }
        public Flowers Flower { get; set; }
    }
}

