using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOS
{
    public class UnitConversionResponse
    {
        public string fromUnit { get; set; }
        public string toUnit { get; set; }
        public double value { get; set; }
        public double convertedValue { get; set; }
    }
}
