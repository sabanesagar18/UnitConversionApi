using DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitConversion.Business.Interfaces
{
    public interface IUnitConversionService<T>
    {
        Task<UnitConversionResponse> GetConversion(UnitConversionRequest unit);
        

    }
}
