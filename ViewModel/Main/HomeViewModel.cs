using System.Windows.Input;
using TestProject.Command;
using TestProject.Core;
using TestProject.Services;
using TestProject.View.Main;

namespace TestProject.ViewModel.Main
{
    public class HomeViewModel : ViewModelBase
    {
        public ICommand QuotationViewCommand { get; }
        public ICommand QuotationDisplayCommand { get; }

        private readonly INavigationService<QuotationCreateViewModel> _quotationCreateNavigationService;
        private readonly INavigationService<QuotationDisplayViewModel> _quotationDisplayNavigationService;

        public HomeViewModel(
            INavigationService<QuotationCreateViewModel> quotationCreateNavigationService,
            INavigationService<QuotationDisplayViewModel> quotationDisplayNavigationService)
        {
            _quotationCreateNavigationService = quotationCreateNavigationService;
            _quotationDisplayNavigationService = quotationDisplayNavigationService;

            QuotationViewCommand = new RelayCommand(NavigateToCreateQuotation);
            QuotationDisplayCommand = new RelayCommand(NavigateToDisplayQuotation);
        }

        private void NavigateToCreateQuotation(object obj)
        {
            _quotationCreateNavigationService.Navigate();
        }

        private void NavigateToDisplayQuotation(object obj)
        {
            _quotationDisplayNavigationService.Navigate();
        }
    }
}
