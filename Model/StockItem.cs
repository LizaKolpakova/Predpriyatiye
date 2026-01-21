using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnterpriceManagement.Model
{
    public class StockItem
    {
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public decimal Income { get; set; }
        public decimal Used { get; set; }
        public decimal Balance => Income - Used;
        public decimal MinBalance { get; set; }
    }
}
