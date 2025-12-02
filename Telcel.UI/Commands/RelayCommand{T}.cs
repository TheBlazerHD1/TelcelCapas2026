using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Telcel.UI.Commands
{
    
    public class RelayCommand<T> : ICommand
    {
        private Action<T> _execute;

        public RelayCommand(Action<T> execute)
        {
            _execute = execute;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) => true;

        public void Execute(object parameter)
        {
            _execute((T)parameter);
        }
    }
}
