using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersShop
{
    public class Bouquets
    {
        public int BouquetID { get; set; }
        public string Name { get; set; }
        public string Composition { get; set; } // Текстовое описание состава
        public decimal Price { get; set; } // Розничная цена букета
        //public decimal? CostPrice { get; set; } // Себестоимость (может быть NULL)
    }
}
