using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using TestProject.Command;
using TestProject.Core;
using TestProject.Database;
using TestProject.Model;

namespace TestProject.ViewModel.Main
{
    public class QuotationCreateViewModel : ViewModelBase
    {
        public RelayCommand OnCancelCommand { get; set; }
        public RelayCommand OnSubmitCommand { get; set; }

        public List<EProductType> ProductTypeList { get; }
        public List<EPackingType> PackingTypeList { get; }

        private QuotationData _quotationData;
        public QuotationData quotationData
        {
            get { return _quotationData; }
            set
            {
                _quotationData = value;
                OnPropertyChanged(nameof(quotationData));
            }
        }

        
        // NEW quotation
        public QuotationCreateViewModel()
        {
            ProductTypeList = Enum.GetValues(typeof(EProductType)).Cast<EProductType>().ToList();
            PackingTypeList = Enum.GetValues(typeof(EPackingType)).Cast<EPackingType>().ToList();

            quotationData = new QuotationData(); // no ID generated

            OnCancelCommand = new RelayCommand(OnCancel);
            OnSubmitCommand = new RelayCommand(OnSubmit);
        }

        // EDIT quotation
        public QuotationCreateViewModel(QuotationData selectedQuotation)
        {
            ProductTypeList = Enum.GetValues(typeof(EProductType)).Cast<EProductType>().ToList();
            PackingTypeList = Enum.GetValues(typeof(EPackingType)).Cast<EPackingType>().ToList();

            quotationData = selectedQuotation; // keep existing ID

            OnCancelCommand = new RelayCommand(OnCancel);
            OnSubmitCommand = new RelayCommand(OnSubmit);
        }



        public void OnCancel(object param)
        {
            var app = (App)Application.Current;
            app.NavigateToHome();
        }

        public void OnSubmit(object param)
        {
            try
            {
                var repo = new QuotationRepository();
                bool success;

                if (repo.QuotationExists(quotationData.QuotationID)) // new method in repo
                {
                    success = repo.UpdateQuotation(quotationData); // EDIT mode
                }
                else
                {
                    success = repo.InsertQuotation(quotationData); // NEW mode
                }

                if (success)
                {
                    MessageBox.Show("Quotation saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    var app = (App)Application.Current;
                    app.NavigateToHome();
                }
                else
                {
                    MessageBox.Show("Failed to save quotation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


    }
}
