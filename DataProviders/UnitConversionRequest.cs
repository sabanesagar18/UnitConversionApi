using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOS
{
    public class UnitConversionRequest
    {
        public string category { get; set; }
        public string fromUnit { get; set; }
        public string toUnit { get; set; }
        public double value { get; set; }
    }
}
