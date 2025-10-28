using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using TestProject.Command;
using TestProject.Core;
using TestProject.Database;
using TestProject.Model;
using TestProject.View.Main;
using TestProject.Services;



namespace TestProject.ViewModel.Main
{
  
    public class QuotationDisplayViewModel : ViewModelBase
    {
        private readonly QuotationRepository _repository;


        public QuotationDisplayViewModel(INavigationService<HomeViewModel> homeNavigationService, bool isDesignTime = false)
        {
            Quotations = new ObservableCollection<QuotationData>();
            LoadQuotationsCommand = new RelayCommand(LoadQuotations);
            EditQuotationCommand = new RelayCommand(EditQuotation);
            DeleteQuotationCommand = new RelayCommand(DeleteQuotation);
            CancelCommand = new RelayCommand(_ => homeNavigationService.Navigate());

            if (!isDesignTime)
            {
                _repository = new QuotationRepository();
                LoadQuotations();
            }
        }

        public ObservableCollection<QuotationData> Quotations { get; set; }
        public ICommand LoadQuotationsCommand { get; }
        public ICommand EditQuotationCommand { get; }
        public ICommand DeleteQuotationCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadQuotations(object obj = null)
        {
            if (_repository == null) return;

            Quotations.Clear();
            var allQuotations = _repository.GetAllQuotations();

            foreach (var q in allQuotations)
                Quotations.Add(q);
        }
        private void EditQuotation(object obj)
        {
            if (obj is Model.QuotationData selectedQuotation)
            {
                var navigationService = ((App)Application.Current).CreateQuotationCreateService(selectedQuotation);
                navigationService.Navigate();
            }
        }






        private void DeleteQuotation(object obj)
        {
            if (obj is Model.QuotationData quotation) // Make sure we are using Model.QuotationData
            {
                // Ask the user for confirmation
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete quotation {quotation.QuotationID}?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (confirm == MessageBoxResult.Yes)
                {
                    // Delete from the database
                    bool success = _repository.DeleteQuotation(quotation.QuotationID);

                    if (success)
                    {
                        MessageBox.Show("Quotation deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadQuotations(); // Refresh the list
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete quotation.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

    }
}
