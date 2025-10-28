using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace TestProject.Data
{


    public class QuotationSingleData
    {
        public ArticleInfo? ArticleInfo { get; set; }

    }

    public class ArticleInfo
    {
        // key
        public string ArticleID { get; set; } = "";

        public string? Brand { get; set; }

    }


    public class DataType
    {

        public static List<string> ConvertEnumToList<T>() where T : Enum
        {
            return Enum.GetNames(typeof(T)).ToList();
        }
    }

    public class QuotationData
    {
        public string QuotationID { get; set; }
        public DateTime DateTime { get; set; }
        public string SupplierName { get; set; }
        public string SupplierID { get; set; }
        public string SupplierAttn { get; set; }
        public string ProductType { get; set; }
        public string PackingType { get; set; }
        public DateTime ValidDateTime { get; set; }
    }
}
