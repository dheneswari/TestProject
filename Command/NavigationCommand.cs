using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Core;
using TestProject.Services;

namespace TestProject.Command
{
    public class NavigateCommand<TViewModel> : CommandBase
         where TViewModel : ViewModelBase
    {
        private readonly INavigationService<TViewModel> _navigationService;
        private Action<object> _execute;

        public NavigateCommand(INavigationService<TViewModel> navigationService,
            Action<object> execute = null)
        {
            _navigationService = navigationService;
            _execute = execute;
        }

        public override void Execute(object parameter)
        {
            if (_execute != null)
            {
                _execute(parameter);
            }

            _navigationService.Navigate();
        }
    }
}
