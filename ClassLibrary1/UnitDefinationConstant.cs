using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    
        public static class UnitDefinitionConstants
        {
        public static readonly Dictionary<string, Dictionary<string, double>> UnitsList =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["length"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["meter"] = 1,
                    ["kilometer"] = 1000,
                    ["centimeter"] = 0.01,
                    ["millimeter"] = 0.001,
                    ["micrometer"] = 0.000001,
                    ["nanometer"] = 0.000000001,
                    ["foot"] = 0.3048,
                    ["inch"] = 0.0254,
                    ["yard"] = 0.9144,
                    ["mile"] = 1609.344
                },

                ["weight"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["kilogram"] = 1,
                    ["gram"] = 0.001,
                    ["milligram"] = 0.000001,
                    ["microgram"] = 0.000000001,
                    ["tonne"] = 1000,
                    ["pound"] = 0.45359237,
                    ["ounce"] = 0.028349523125
                },

                ["time"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["second"] = 1,
                    ["minute"] = 60,
                    ["hour"] = 3600,
                    ["day"] = 86400,
                    ["week"] = 604800
                },

                ["area"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["squaremeter"] = 1,
                    ["squarekilometer"] = 1000000,
                    ["squarecentimeter"] = 0.0001,
                    ["squarefoot"] = 0.09290304,
                    ["squareinch"] = 0.00064516,
                    ["acre"] = 4046.8564224,
                    ["hectare"] = 10000
                },

                ["volume"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["liter"] = 1,
                    ["milliliter"] = 0.001,
                    ["cubicmeter"] = 1000,
                    ["cubiccentimeter"] = 0.001,
                    ["gallon"] = 3.785411784,
                    ["quart"] = 0.946352946,
                    ["pint"] = 0.473176473
                },

                ["speed"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["meterpersecond"] = 1,
                    ["kilometerperhour"] = 0.2777777778,
                    ["mileperhour"] = 0.44704,
                    ["footpersecond"] = 0.3048,
                    ["knot"] = 0.514444
                },

                ["pressure"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["pascal"] = 1,
                    ["kilopascal"] = 1000,
                    ["bar"] = 100000,
                    ["psi"] = 6894.757293,
                    ["atmosphere"] = 101325
                },

                ["energy"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["joule"] = 1,
                    ["kilojoule"] = 1000,
                    ["calorie"] = 4.184,
                    ["kilocalorie"] = 4184,
                    ["watthour"] = 3600,
                    ["kilowatthour"] = 3600000
                },

                ["power"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["watt"] = 1,
                    ["kilowatt"] = 1000,
                    ["megawatt"] = 1000000,
                    ["horsepower"] = 745.699872
                },

                ["datasize"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["byte"] = 1,
                    ["kilobyte"] = 1024,
                    ["megabyte"] = 1048576,
                    ["gigabyte"] = 1073741824,
                    ["terabyte"] = 1099511627776
                },

                ["temperature"] = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["kelvin"] = 1,
                    ["celsius"] = 1,
                    ["fahrenheit"] = 1
                }
            };

        public static bool IsTemperatureCategory(string category)
        {
            return category.Equals("temperature", StringComparison.OrdinalIgnoreCase);
        }

        public static double ConvertTemperature(string fromUnit, string toUnit, double value)
        {
            double kelvinValue = fromUnit.ToLower() switch
            {
                "celsius" => value + 273.15,
                "fahrenheit" => (value - 32) * 5 / 9 + 273.15,
                "kelvin" => value,
                _ => throw new ArgumentException($"Unknown temperature unit: {fromUnit}")
            };

            return toUnit.ToLower() switch
            {
                "celsius" => kelvinValue - 273.15,
                "fahrenheit" => (kelvinValue - 273.15) * 9 / 5 + 32,
                "kelvin" => kelvinValue,
                _ => throw new ArgumentException($"Unknown temperature unit: {toUnit}")
            };
        }

        public static bool IsValidCategory(string category)
            {
                return UnitsList.ContainsKey(category);
            }

            public static bool IsValidUnit(string category, string unit)
            {
                return UnitsList.TryGetValue(category, out var units) &&
                   units.ContainsKey(unit);
            }

            public static double GetFactor(string category, string unit)
            {
                return UnitsList[category][unit];
            }

            /// <summary>
            /// Returns all supported category names.
            /// </summary>
            public static IEnumerable<string> GetAllCategories()
            {
                return UnitsList.Keys;
            }

            /// <summary>
            /// Returns all supported units for a given category.
            /// </summary>
            public static IEnumerable<string> GetUnitsForCategory(string category)
            {
                return UnitsList.TryGetValue(category, out var units)
                    ? units.Keys
                    : Enumerable.Empty<string>();
            }
        }
}
