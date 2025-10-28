using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject.Core;
using TestProject.Services;

namespace TestProject.Command
{
    public class ParameterPassingCommand<TViewModel> : CommandBase
        where TViewModel : ViewModelBase
    {
        private readonly INavigationService<TViewModel> _navigationService;
        private Action<object> _execute;

        public ParameterPassingCommand(
            INavigationService<TViewModel> navigationService,
            Action<object> execute = null)
        {
            _navigationService = navigationService;
            _execute = execute;
        }

        public override void Execute(object parameter)
        {
            _execute?.Invoke(parameter);

            _navigationService.Navigate();
        }

        public void CustomExecute(object VM)
        {
            ViewModelBase Base = (ViewModelBase)VM;
            _navigationService.CustomNavigate(Base);
        }
    }
}
