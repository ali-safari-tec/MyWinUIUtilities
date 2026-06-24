using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWinUIUtilities.Tools
{
    public class RegionName
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public static List<RegionName> Regions()
        {
            var region = CultureInfo.GetCultures(CultureTypes.SpecificCultures).Select(c => new RegionInfo(c.Name)).DistinctBy(r => r.Name).Select(r => new RegionName
            {
                Code = r.TwoLetterISORegionName,
                Name = r.EnglishName
            }).OrderBy(r => r.Name).ToList();

            return region;
        }
    }
}
