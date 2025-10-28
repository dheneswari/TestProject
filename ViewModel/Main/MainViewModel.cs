using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TestProject.Core;
using TestProject.Stores;
using TestProject.ViewModel.Navigation;

namespace TestProject.ViewModel.Main
{
    public class MainViewModel : ViewModelBase
    {
        private readonly NavigationStore _navigationStore;
     

        private ViewModelBase _CurrentViewModel;

        public ViewModelBase CurrentViewModel
        {
            get { return _CurrentViewModel; }
            set
            {
                _CurrentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
             
            }
        }

     
        public MainViewModel(NavigationStore navigationStore)
        {
            _navigationStore=navigationStore;
            CurrentViewModel= _navigationStore.CurrentViewModel;
            navigationStore.CurrentViewModelChanged += OnCurrentViewModelChanged;    

        }
        
        private void OnCurrentViewModelChanged()
        {
            CurrentViewModel = _navigationStore.CurrentViewModel;
        }


    }
}
