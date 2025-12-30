using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

/// <summary>
/// Description résumée de Constants
/// </summary>
 namespace Pageflakes.Common
{
    public static class Constants
    {
        public const string VERSION_SUFFIX = "213en";
        public static string SITE_PREFIX = "http://10.0.0.1/Pageflakes/";
        public const string IMAGE_PREFIX = "http://10.0.0.1/Pagflakes/images";
        public const string DEFAULT_THEME_PATH = "T12";
        public const string DEFAULT_STYLE_SHEET = "/f.axd?s=CSS1&t=c&v=213";
    
    

    

        
    [Serializable]
    public class location

    {
        //public string IP { get; set; }       // IP
        public string CountryName { get; set; }
        public string RegionName { get; set; }       
        public string City { get; set; }
        public int TimeZone { get; set; }
        public int ZipCode { get; set; }

        /*
        public string CountryCode { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        public string Status { get; set; }
        public string Message { get; set; }
        public string RegionName { get; set; }
        */
    }

    }

}