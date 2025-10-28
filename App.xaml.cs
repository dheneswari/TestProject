using Prism.Events;
using System.Windows;
using TestProject.Core;
using TestProject.Data;
using TestProject.Services;
using TestProject.Stores;
using TestProject.View.Main;
using TestProject.ViewModel.Main;

namespace TestProject
{
    public partial class App : Application
    {
        private INavigationService<HomeViewModel> homeNavigationService;
        private readonly NavigationStore _navigationStore;
        private readonly IEventAggregator _eventAggregator;

        public App()
        {
            _navigationStore = new NavigationStore();
            _eventAggregator = new EventAggregator();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var navigationBarViewModel = CreateNavigationBarViewModel();

            homeNavigationService = CreateHomeNavigationService();
            homeNavigationService.Navigate();

            
            var mainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(_navigationStore)
            };
            mainWindow.Show();

            base.OnStartup(e);
        }

        private NavigationBarViewModel CreateNavigationBarViewModel()
        {
            return new NavigationBarViewModel(CreateHomeNavigationService());
        }
        public INavigationService<QuotationCreateViewModel> CreateQuotationCreateService(Model.QuotationData quotation = null)
        {
            return new LayoutNavigationService<QuotationCreateViewModel>(
                _navigationStore,
                () => quotation == null
                    ? new QuotationCreateViewModel()   // NEW
                    : new QuotationCreateViewModel(quotation), // EDIT
                CreateNavigationBarViewModel
            );
        }



        public INavigationService<QuotationDisplayViewModel> CreateQuotationDisplayService()
        {
            return new LayoutNavigationService<QuotationDisplayViewModel>(
                _navigationStore,
                () => new QuotationDisplayViewModel(CreateHomeNavigationService()), // inject Home navigation
                CreateNavigationBarViewModel
            );
        }


        public INavigationService<HomeViewModel> CreateHomeNavigationService()
        {
            return new LayoutNavigationService<HomeViewModel>(
                _navigationStore,
                () => new HomeViewModel(
                    CreateQuotationCreateService(),
                    CreateQuotationDisplayService()
                ),
                CreateNavigationBarViewModel
            );
        }

        
        public void NavigateToPage(ViewModelBase viewModel)
        {
            _navigationStore.CurrentViewModel = viewModel;
        }

        public void NavigateToHome()
        {
            homeNavigationService.Navigate();
        }

        
    }
}
