using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Core;
using TestProject.Data;

namespace TestProject.Model
{
    public enum EProductType
    {
        EType1,
        EType2
    }
    public enum EPackingType
    {
        EType1,
        EType2
    }

    public class QuotationData : ObservableObject 
    {
        // --- Private backing fields ---
        private string? _quotationID;
        private DateTime _dateTime = DateTime.Now;
        private string? _supplierName;
        private string? _supplierID;
        private string? _supplierAttn;
        private EProductType _productType;
        private EPackingType _packingType;
        private DateTime _validDateTime = DateTime.Now.AddDays(30);


        // --- Public properties ---

        public string? QuotationID
        {
            get => _quotationID;
            set
            {
                if (_quotationID != value)
                {
                    _quotationID = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime DateTime
        {
            get => _dateTime;
            set
            {
                if (_dateTime != value)
                {
                    _dateTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? SupplierName
        {
            get => _supplierName;
            set
            {
                if (_supplierName != value)
                {
                    _supplierName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? SupplierID
        {
            get => _supplierID;
            set
            {
                if (_supplierID != value)
                {
                    _supplierID = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? SupplierAttn
        {
            get => _supplierAttn;
            set
            {
                if (_supplierAttn != value)
                {
                    _supplierAttn = value;
                    OnPropertyChanged();
                }
            }
        }

        public EProductType ProductType
        {
            get => _productType;
            set
            {
                if (_productType != value)
                {
                    _productType = value;
                    OnPropertyChanged();
                }
            }
        }

        public EPackingType PackingType
        {
            get => _packingType;
            set
            {
                if (_packingType != value)
                {
                    _packingType = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime ValidDateTime
        {
            get => _validDateTime;
            set
            {
                if (_validDateTime != value)
                {
                    _validDateTime = value;
                    OnPropertyChanged();
                }
            }
        }

        public static implicit operator QuotationData(Data.QuotationData v)
        {
            throw new NotImplementedException();
        }
    }
}
