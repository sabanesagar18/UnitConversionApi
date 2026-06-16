using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversion.Business
{
    public class InvalidUnitConversionException : Exception
    {
        public InvalidUnitConversionException()
            : base("Invalid category or unit provided for conversion.")
        {        }
        public InvalidUnitConversionException(string message) : base(message)
        {        }

        public InvalidUnitConversionException(string message, Exception innerException)
            : base(message, innerException)
        {        }
        
    }
}
